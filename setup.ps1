# Task Management API - Setup Script

Write-Host "🚀 Task Management API - Setup Wizard" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""

# Check .NET installation
Write-Host "📋 Verificando pré-requisitos..." -ForegroundColor Yellow
Write-Host ""

try {
    $dotnetVersion = dotnet --version
    Write-Host "✅ .NET SDK encontrado: $dotnetVersion" -ForegroundColor Green
} catch {
    Write-Host "❌ .NET SDK não encontrado!" -ForegroundColor Red
    Write-Host "Por favor, instale o .NET 10 SDK: https://dotnet.microsoft.com/download" -ForegroundColor Yellow
    exit 1
}

Write-Host ""
Write-Host "🔧 Restaurando dependências..." -ForegroundColor Yellow
dotnet restore TaskManagement.sln

if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Dependências restauradas com sucesso!" -ForegroundColor Green
} else {
    Write-Host "❌ Erro ao restaurar dependências" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "🏗️  Compilando solução..." -ForegroundColor Yellow
dotnet build TaskManagement.sln --configuration Release

if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Compilação concluída com sucesso!" -ForegroundColor Green
} else {
    Write-Host "❌ Erro na compilação" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "🧪 Executando testes..." -ForegroundColor Yellow
dotnet test TaskManagement.sln --no-build --configuration Release

if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Todos os testes passaram!" -ForegroundColor Green
} else {
    Write-Host "⚠️  Alguns testes falharam" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "✨ Setup concluído!" -ForegroundColor Green
Write-Host ""
Write-Host "Para executar a API:" -ForegroundColor Cyan
Write-Host "  cd src/TaskManagement.API" -ForegroundColor White
Write-Host "  dotnet run" -ForegroundColor White
Write-Host ""
Write-Host "A API estará disponível em:" -ForegroundColor Cyan
Write-Host "  🌐 https://localhost:5001" -ForegroundColor White
Write-Host "  📚 Swagger: https://localhost:5001" -ForegroundColor White
Write-Host ""
Write-Host "Para executar com Docker:" -ForegroundColor Cyan
Write-Host "  docker-compose up" -ForegroundColor White
Write-Host ""
Write-Host "Bom desenvolvimento! 🚀" -ForegroundColor Green
