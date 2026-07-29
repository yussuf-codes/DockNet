# syntax=docker/dockerfile:1

ARG DOTNET_VERSION=10.0

FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_VERSION} AS build

WORKDIR /src

COPY ["src/HelloDocker.API/HelloDocker.API.csproj", "src/HelloDocker.API/HelloDocker.API.csproj"]
RUN dotnet restore "src/HelloDocker.API/HelloDocker.API.csproj"

COPY . .
RUN dotnet publish "src/HelloDocker.API/HelloDocker.API.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:${DOTNET_VERSION} AS final

WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080 \
    DOTNET_EnableDiagnostics=0

EXPOSE 8080

COPY --from=build --chown=$APP_UID:$APP_UID /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "HelloDocker.API.dll"]
