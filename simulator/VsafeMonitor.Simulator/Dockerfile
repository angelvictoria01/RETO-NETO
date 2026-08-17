FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY simulator/VsafeMonitor.Simulator/VsafeMonitor.Simulator.csproj ./simulator/VsafeMonitor.Simulator/
COPY global.json ./

RUN dotnet restore ./simulator/VsafeMonitor.Simulator/VsafeMonitor.Simulator.csproj

COPY simulator/ ./simulator/
COPY global.json ./

RUN dotnet publish ./simulator/VsafeMonitor.Simulator/VsafeMonitor.Simulator.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/runtime:8.0 AS runtime
WORKDIR /app

COPY --from=build /app ./

VOLUME ["/app/simulator-data"]

ENTRYPOINT ["dotnet", "VsafeMonitor.Simulator.dll"]
