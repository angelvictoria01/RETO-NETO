FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY backend/VsafeMonitor.sln ./backend/
COPY backend/src/VsafeMonitor.Domain/VsafeMonitor.Domain.csproj ./backend/src/VsafeMonitor.Domain/
COPY backend/src/VsafeMonitor.Application/VsafeMonitor.Application.csproj ./backend/src/VsafeMonitor.Application/
COPY backend/src/VsafeMonitor.Infrastructure/VsafeMonitor.Infrastructure.csproj ./backend/src/VsafeMonitor.Infrastructure/
COPY backend/src/VsafeMonitor.Api/VsafeMonitor.Api.csproj ./backend/src/VsafeMonitor.Api/
COPY backend/tests/VsafeMonitor.Tests/VsafeMonitor.Tests.csproj ./backend/tests/VsafeMonitor.Tests/
COPY global.json ./

RUN dotnet restore ./backend/src/VsafeMonitor.Api/VsafeMonitor.Api.csproj

COPY backend/ ./backend/
COPY global.json ./

RUN dotnet publish ./backend/src/VsafeMonitor.Api/VsafeMonitor.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

RUN apt-get update && apt-get install -y --no-install-recommends curl && rm -rf /var/lib/apt/lists/*

COPY --from=build /app ./

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

HEALTHCHECK --interval=15s --timeout=5s --start-period=30s --retries=5 \
  CMD curl -f http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "VsafeMonitor.Api.dll"]
