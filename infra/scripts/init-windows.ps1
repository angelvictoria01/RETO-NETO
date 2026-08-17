# Script de inicializacion para Windows (PowerShell).
# Verifica prerequisitos, crea .env si no existe, y levanta el entorno completo con Docker Compose.
#
# Uso:
#   powershell -ExecutionPolicy Bypass -File .\infra\scripts\init-windows.ps1

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
Set-Location $repoRoot

Write-Host "== VSAFE Monitor Cloud - inicializacion (Windows) ==" -ForegroundColor Cyan

function Test-Command($name) {
    return $null -ne (Get-Command $name -ErrorAction SilentlyContinue)
}

if (-not (Test-Command "docker")) {
    Write-Error "Docker no esta disponible en PATH. Instala Docker Desktop: https://www.docker.com/products/docker-desktop/"
    exit 1
}

try {
    docker ps | Out-Null
} catch {
    Write-Error "Docker Desktop no esta corriendo. Abre Docker Desktop y espera a que el motor este activo."
    exit 1
}

if (-not (Test-Path ".env")) {
    Write-Host "Creando .env a partir de .env.example ..." -ForegroundColor Yellow
    Copy-Item ".env.example" ".env"
}

Write-Host "Levantando servicios (postgres, emqx, api, simulator, web)..." -ForegroundColor Cyan
docker compose up --build -d

Write-Host ""
Write-Host "Esperando a que la API este saludable..." -ForegroundColor Cyan
$maxAttempts = 40
$attempt = 0
$healthy = $false
while ($attempt -lt $maxAttempts) {
    try {
        $resp = Invoke-WebRequest -Uri "http://localhost:5080/health" -UseBasicParsing -TimeoutSec 3
        if ($resp.StatusCode -eq 200) { $healthy = $true; break }
    } catch { }
    Start-Sleep -Seconds 3
    $attempt++
}

if ($healthy) {
    Write-Host ""
    Write-Host "Entorno listo." -ForegroundColor Green
    Write-Host "  Frontend:          http://localhost:3000"
    Write-Host "  API (Swagger):     http://localhost:5080/swagger"
    Write-Host "  EMQX Dashboard:    http://localhost:18083  (admin / public)"
    Write-Host ""
    Write-Host "Credenciales demo (contrasena: Vsafe2026!):"
    Write-Host "  admin@vsafe.demo, monitorista@vsafe.demo, soporte@vsafe.demo,"
    Write-Host "  supervisor@vsafe.demo, direccion@vsafe.demo, cliente@vsafe.demo"
} else {
    Write-Warning "La API no respondio saludable a tiempo. Revisa los logs con: docker compose logs api"
}
