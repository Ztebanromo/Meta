# Script de verificacion para la capa de Dominio de MetaGenerator

$ErrorActionPreference = "Stop"

Write-Host "================================================" -ForegroundColor Cyan
Write-Host "   MetaGenerator: Verificacion de Dominio" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan

# 1. Restauración
Write-Host "`n[1/3] Restaurando dependencias..." -ForegroundColor Yellow
dotnet restore src/MetaGenerator.Tests/MetaGenerator.Domain.Tests.csproj

# 2. Compilación
Write-Host "[2/3] Compilando capa de Dominio y Tests..." -ForegroundColor Yellow
dotnet build src/MetaGenerator.Tests/MetaGenerator.Domain.Tests.csproj --configuration Release --no-restore

# 3. Ejecución de Pruebas
Write-Host "[3/3] Ejecutando pruebas unitarias..." -ForegroundColor Yellow
dotnet test src/MetaGenerator.Tests/MetaGenerator.Domain.Tests.csproj --configuration Release --no-build --logger "console;verbosity=normal"

$testResult = $LASTEXITCODE

if ($testResult -eq 0) {
    Write-Host "`n[OK] VERIFICACION EXITOSA: La capa de dominio cumple todas las reglas de negocio." -ForegroundColor Green
} else {
    Write-Host "`n[ERROR] FALLO EN LA VERIFICACION: Revisa los errores arriba." -ForegroundColor Red
    exit 1
}

Write-Host "`nPresione cualquier tecla para salir..."
