# ── Stage 1: Build & Test ────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /src

# Restore cached separately — only invalidated when .csproj files change
COPY CustomerSupport.Api/CustomerSupport.Api.csproj          CustomerSupport.Api/
COPY CustomerSupport.Api.Tests/CustomerSupport.Api.Tests.csproj CustomerSupport.Api.Tests/
RUN dotnet restore CustomerSupport.Api.Tests/CustomerSupport.Api.Tests.csproj

# Copy source and compile once
COPY CustomerSupport.Api/      CustomerSupport.Api/
COPY CustomerSupport.Api.Tests/ CustomerSupport.Api.Tests/
RUN dotnet build CustomerSupport.Api.Tests/CustomerSupport.Api.Tests.csproj \
    --no-restore --configuration Release

# Test and publish reuse the compiled output — no recompilation
RUN dotnet test CustomerSupport.Api.Tests/CustomerSupport.Api.Tests.csproj \
    --no-restore --no-build --configuration Release \
    --logger "console;verbosity=minimal"

RUN dotnet publish CustomerSupport.Api/CustomerSupport.Api.csproj \
    --no-restore --no-build --configuration Release \
    --output /app/publish

# ── Stage 2: Runtime ─────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime

WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "CustomerSupport.Api.dll"]
