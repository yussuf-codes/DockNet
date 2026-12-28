# syntax=docker/dockerfile:1@sha256:572cebbc2b15e6f84c077742952674889cb63cd5e9b80abdffcbe587b6f19183

FROM mcr.microsoft.com/dotnet/sdk:11.0@sha256:d50f6bd1a60bcc7a16eb0ea542e5663a7ddba5308a35f106c53e5c4465873831 AS build
WORKDIR /src

COPY src/HelloDocker.API/HelloDocker.API.csproj ./
RUN --mount=type=tmpfs,target=/tmp dotnet restore HelloDocker.API.csproj

COPY src/HelloDocker.API/ ./
RUN dotnet publish HelloDocker.API.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0-resolute-chiseled@sha256:a6fc620aae47a926d932f1e076c5f0e97028e39ae3619ddffb8bdc7570b163d4
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080 \
    DOTNET_EnableDiagnostics=0
EXPOSE 8080

# Leave the binaries owned by root so the service account cannot modify them.
COPY --from=build --chmod=a=rX /app/publish/ ./
USER $APP_UID

HEALTHCHECK --interval=30s --timeout=5s --start-period=10s --retries=3 \
    CMD ["dotnet", "HelloDocker.API.dll", "--healthcheck"]

ENTRYPOINT ["dotnet", "HelloDocker.API.dll"]
