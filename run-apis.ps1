# Script simplificado para iniciar as APIs do BookStore
Write-Host "🚀 Iniciando BookStore APIs..." -ForegroundColor Green

# Iniciar ISBN API
Write-Host "📚 Iniciando ISBN API na porta 5002..." -ForegroundColor Cyan
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd 'src\Web\Web.BookStore.Api.Isbn'; dotnet run --urls https://localhost:5002"

# Aguardar 3 segundos
Start-Sleep -Seconds 3

# Iniciar Catalog API  
Write-Host "📖 Iniciando Catalog API na porta 5001..." -ForegroundColor Cyan
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd 'src\Web\Web.BookStore.Api.Catalog'; dotnet run --urls https://localhost:5001"

Write-Host "`n✅ APIs iniciadas!" -ForegroundColor Green
Write-Host "`n📋 URLs de acesso:" -ForegroundColor Yellow
Write-Host "  🔍 ISBN API Swagger: https://localhost:5002/swagger" -ForegroundColor White
Write-Host "  📚 Catalog API Swagger: https://localhost:5001/swagger" -ForegroundColor White
Write-Host ""
Write-Host "⚠️  Aguarde alguns segundos para as APIs iniciarem completamente..." -ForegroundColor Red
