# Script para executar todas as APIs do BookStore
Write-Host "🚀 Iniciando BookStore APIs..." -ForegroundColor Green

# Função para iniciar uma API
function Start-Api {
    param(
        [string]$ProjectPath,
        [string]$ApiName,
        [string]$Port
    )
    
    Write-Host "🔄 Iniciando $ApiName na porta $Port..." -ForegroundColor Cyan
    
    Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$ProjectPath'; dotnet run --urls https://localhost:$Port" -WindowStyle Normal
    Start-Sleep -Seconds 2
}

# Obter diretório atual
$currentDir = Get-Location

# Iniciar APIs
Start-Api -ProjectPath "$currentDir\src\Web\Web.BookStore.Api.Isbn" -ApiName "ISBN API" -Port "5002"
Start-Api -ProjectPath "$currentDir\src\Web\Web.BookStore.Api.Catalog" -ApiName "Catalog API" -Port "5001"

Write-Host ""
Write-Host "✅ APIs iniciadas!" -ForegroundColor Green
Write-Host ""
Write-Host "📋 URLs de acesso:" -ForegroundColor Yellow
Write-Host "  🔍 ISBN API Swagger: https://localhost:5002/swagger" -ForegroundColor White
Write-Host "  📚 Catalog API Swagger: https://localhost:5001/swagger" -ForegroundColor White
Write-Host "  🧪 Teste ISBN: https://localhost:5002/api/isbn/9781234567890" -ForegroundColor White
Write-Host ""
Write-Host "⚠️  Notas:" -ForegroundColor Red
Write-Host "  - A ISBN API funciona independentemente (consome Google Books API)" -ForegroundColor Yellow
Write-Host "  - A Catalog API está conectada ao Oracle Database da FIAP" -ForegroundColor Green
Write-Host "  - Ambas as APIs possuem documentação Swagger completa" -ForegroundColor Yellow
Write-Host "  - Pressione qualquer tecla para continuar..." -ForegroundColor Gray

$null = Read-Host
