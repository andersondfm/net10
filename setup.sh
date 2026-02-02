#!/bin/bash

echo "🚀 Task Management API - Setup Wizard"
echo "====================================="
echo ""

# Check .NET installation
echo "📋 Verificando pré-requisitos..."
echo ""

if command -v dotnet &> /dev/null; then
    DOTNET_VERSION=$(dotnet --version)
    echo "✅ .NET SDK encontrado: $DOTNET_VERSION"
else
    echo "❌ .NET SDK não encontrado!"
    echo "Por favor, instale o .NET 10 SDK: https://dotnet.microsoft.com/download"
    exit 1
fi

echo ""
echo "🔧 Restaurando dependências..."
dotnet restore TaskManagement.sln

if [ $? -eq 0 ]; then
    echo "✅ Dependências restauradas com sucesso!"
else
    echo "❌ Erro ao restaurar dependências"
    exit 1
fi

echo ""
echo "🏗️  Compilando solução..."
dotnet build TaskManagement.sln --configuration Release

if [ $? -eq 0 ]; then
    echo "✅ Compilação concluída com sucesso!"
else
    echo "❌ Erro na compilação"
    exit 1
fi

echo ""
echo "🧪 Executando testes..."
dotnet test TaskManagement.sln --no-build --configuration Release

if [ $? -eq 0 ]; then
    echo "✅ Todos os testes passaram!"
else
    echo "⚠️  Alguns testes falharam"
fi

echo ""
echo "✨ Setup concluído!"
echo ""
echo "Para executar a API:"
echo "  cd src/TaskManagement.API"
echo "  dotnet run"
echo ""
echo "A API estará disponível em:"
echo "  🌐 https://localhost:5001"
echo "  📚 Swagger: https://localhost:5001"
echo ""
echo "Para executar com Docker:"
echo "  docker-compose up"
echo ""
echo "Bom desenvolvimento! 🚀"
