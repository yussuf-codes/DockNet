#!/usr/bin/env bash
set -euo pipefail

container=$(docker compose ps -q api)
docker inspect "$container" | jq -e '.[0] |
    .State.Health.Status == "healthy" and
    (.Config.User | test("^[1-9][0-9]*$")) and
    .HostConfig.ReadonlyRootfs and
    (.HostConfig.CapDrop | index("ALL") != null) and
    (.HostConfig.SecurityOpt | index("no-new-privileges:true") != null)
' >/dev/null
echo "Container health and security settings passed"

base=http://127.0.0.1:5001
curl --fail --silent --show-error --max-time 5 "$base/" |
    jq -e '.message == "Hello from Docker!"' >/dev/null
echo "Welcome response passed"

curl --fail --silent --show-error --max-time 5 "$base/health" |
    jq -e '.status == "Healthy" and
           (.timestamp | test("(Z|\\+00:00)$") and
            (sub("(\\.[0-9]+)?(Z|\\+00:00)$"; "Z") | fromdateiso8601 > 0))' >/dev/null
echo "Health response and UTC timestamp passed"

docker compose exec -T api dotnet HelloDocker.API.dll --healthcheck
# The probe must fail when the target is unreachable.
if docker compose exec -T -e ASPNETCORE_HTTP_PORTS=1 api dotnet HelloDocker.API.dll --healthcheck; then
    echo "Probe incorrectly accepted a closed port" >&2
    exit 1
else
    test "$?" -eq 1
fi
echo "Unreachable endpoint rejected"
