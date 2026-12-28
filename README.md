# DockNet

DockNet is a C# reference project for running an ASP.NET Core 11 Minimal API in Docker. It shows how to keep the runtime image small, check that the service can answer HTTP requests, and test the same image that CI scans for vulnerabilities.

## Architecture

A single stateless service handles two JSON routes. It needs no database, message broker, or external service. With Docker Compose, requests follow this path.

```text
Client on 127.0.0.1:5001
    │
    ▼
Kestrel in the API container (port 8080)
    ├── GET /        → greeting
    └── GET /health  → service status and UTC timestamp
```

[Program.cs](src/DockNet.API/Program.cs) maps both routes to typed handlers in [Endpoints.cs](src/DockNet.API/Endpoints.cs). Docker also runs the same application with `--healthcheck`. In that mode, [HealthProbe.cs](src/DockNet.API/HealthProbe.cs) calls the running server over loopback and exits with a status code Docker can interpret.

## Design decisions

| Choice | Why it matters |
| --- | --- |
| [Multi-stage Docker build](Dockerfile) | Restoring the project before copying the source lets Docker reuse cached dependencies when only C# files change. The final image contains the published application and the Ubuntu Chiseled ASP.NET runtime, leaving the SDK behind. |
| Built-in .NET health probe | A real HTTP request checks routing and response handling. Reusing the application lets the image stay free of shells, curl, and package managers. |
| [Least-privilege runtime](docker-compose.yml) | The non-root process can read its binaries but cannot overwrite them. Compose drops all Linux capabilities and provides a small writable area for temporary files. |
| Digest-pinned base images | Rebuilds use the same base layers even when tags move. Security patches require an explicit digest update and a new build. |
| [Two levels of testing](.github/workflows/ci.yml) | xUnit exercises handlers and probe failures without a server. [Smoke tests](tests/smoke.sh) catch issues that only appear in the container, such as incorrect ports, file permissions, or a broken health command. |

## Run and test with Docker Compose

Use Docker Engine with BuildKit and Docker Compose v2, or Docker Desktop. The smoke tests also require Bash, curl and jq on the host.

```bash
docker compose up --build --wait --wait-timeout 90 api
bash tests/smoke.sh
curl http://127.0.0.1:5001/
curl http://127.0.0.1:5001/health
docker compose down
```

| Endpoint | Expected HTTP 200 response |
| --- | --- |
| `GET /` | `{"message":"Hello from DockNet!"}` |
| `GET /health` | `{"status":"Healthy","timestamp":"2026-01-01T00:00:00+00:00"}` with the current UTC time |

Compose runs in `Production` and publishes port `8080` only on the host's loopback address at port `5001`. It drops all Linux capabilities, prevents privilege escalation, and mounts a read-only root filesystem with a 16 MiB temporary filesystem at `/tmp`.

## Run with Docker alone

```bash
docker build --tag docknet-api:local .
docker run --rm --init --publish 127.0.0.1:5001:8080 \
  --read-only --tmpfs /tmp:rw,noexec,nosuid,nodev,size=16m,mode=1777 \
  --cap-drop ALL --security-opt no-new-privileges:true docknet-api:local
```

## Run from source

Install the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), then run the following from the repository root.

```bash
dotnet restore
dotnet build --configuration Release --no-restore
dotnet run --project src/DockNet.API -c Release --no-build --launch-profile http
```

The HTTP launch profile uses `Development` on port 5001. Stop the Compose service before using the same port.

## Unit tests

Run `dotnet test --configuration Release` from the repository root with the .NET 11 SDK.
The xUnit tests exercise both endpoint handlers and the health probe with simulated HTTP responses. They run without Docker or a listening server.

## Image and health checks

The image disables .NET diagnostics and uses invariant globalization. Revisit that choice if the API needs culture-specific behavior. Update `.dockerignore` when adding source directories or runtime assets.

Docker invokes `dotnet DockNet.API.dll --healthcheck` to request `/health` on loopback. The probe uses the first port in `ASPNETCORE_HTTP_PORTS` (default `8080`), bypasses proxies, rejects redirects and requires HTTP 200 within three seconds. If changing the listener, keep that port and the container port mapping in sync. After a 10-second startup period, three consecutive failures at 30-second intervals mark the container unhealthy.

Docker's restart policy alone does not replace an unhealthy running container. Configure the deployment platform to monitor health and handle recovery. Add separate readiness checks if dependencies become necessary to serve requests.

## Release checks

[GitHub Actions](.github/workflows/ci.yml) runs on pull requests, pushes to `master`, manual dispatch and a weekly schedule. It builds the Release configuration, runs the unit tests, starts Compose, tests both endpoints and container restrictions, and checks that the probe rejects an unreachable port. Trivy scans an archive of the tested image without access to the Docker socket. High or critical vulnerabilities and scan errors fail the job.

Review Dependabot updates for Docker base images and GitHub Actions weekly. Refresh the pinned Trivy image in the workflow and Dockerfile frontend digest when updating build tools. Require a passing CI run before deploying and deploy the tested image by digest. CI does not publish images.

For public traffic, configure TLS termination, rate limits and any required authentication at the ingress. Restrict health endpoint access to monitoring infrastructure. Set CPU and memory limits based on workload measurements.
