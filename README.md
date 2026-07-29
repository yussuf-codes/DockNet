# HelloDocker

HelloDocker is a small, production-minded ASP.NET Core 10 API that demonstrates how to package and run a .NET service with Docker. It uses a cache-friendly multi-stage build, a minimal ASP.NET Core runtime image, and a non-root container user.

## Highlights

- ASP.NET Core 10 minimal API
- Multi-stage Docker build with layer caching
- Small runtime-only final image
- Non-root execution and disabled diagnostic port
- Docker Compose configuration for local development
- JSON welcome and health endpoints

## API

| Method | Path | Purpose |
| --- | --- | --- |
| `GET` | `/` | Returns the service name and welcome message. |
| `GET` | `/health` | Returns a lightweight health response and UTC timestamp. |

Example response from `/`:

```json
{
  "message": "Hello from Docker!",
  "service": "HelloDocker.API"
}
```

## Requirements

Choose one of the following workflows:

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) or Docker Engine with Docker Compose
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) for running the API without Docker

## Quick start with Docker Compose

```bash
docker compose up --build
```

The API is available at `http://localhost:5001`.

```bash
curl http://localhost:5001/
curl http://localhost:5001/health
```

Stop and remove the container:

```bash
docker compose down
```

## Run with Docker

Build the image:

```bash
docker build --tag hello-docker-api:local .
```

Run it locally:

```bash
docker run --rm --publish 5001:8080 hello-docker-api:local
```

## Run with the .NET SDK

```bash
dotnet restore
dotnet run --project src/HelloDocker.API
```

The development server prints its listening URL to the terminal. Use that URL when calling the endpoints.

## Project structure

```text
.
├── Dockerfile
├── docker-compose.yml
├── HelloDocker.slnx
└── src/
    └── HelloDocker.API/
        ├── HelloDocker.API.csproj
        ├── Program.cs
        ├── appsettings.Development.json
        └── appsettings.json
```

## Configuration

The container listens on port `8080`. Docker Compose maps host port `5001` to that container port.

Common environment variables:

| Variable | Default in container | Description |
| --- | --- | --- |
| `ASPNETCORE_HTTP_PORTS` | `8080` | HTTP port used inside the container. |
| `ASPNETCORE_ENVIRONMENT` | `Production` | ASP.NET Core runtime environment. Compose sets it to `Development`. |

## Production notes

- The final image runs as the built-in unprivileged .NET container user.
- `no-new-privileges` is enabled in the Compose service.
- Put TLS termination, authentication, rate limiting, and external health monitoring at the appropriate platform or reverse-proxy layer before using this sample in production.

## License

No license has been added. Add a license before redistributing or accepting external contributions.
