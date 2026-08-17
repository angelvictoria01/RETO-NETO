# Reinicia los datos de demostracion: detiene los contenedores, borra los volumenes de
# PostgreSQL y del simulador (SQLite), y vuelve a levantar el entorno desde cero.
#
# Uso:
#   powershell -ExecutionPolicy Bypass -File .\infra\scripts\reset-demo-data.ps1

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
Set-Location $repoRoot

Write-Host "Deteniendo servicios y eliminando volumenes de datos..." -ForegroundColor Yellow
docker compose down -v

Write-Host "Levantando entorno con datos de demostracion frescos..." -ForegroundColor Cyan
docker compose up --build -d

Write-Host "Listo. La base de datos y el simulador se volveran a sembrar automaticamente." -ForegroundColor Green
