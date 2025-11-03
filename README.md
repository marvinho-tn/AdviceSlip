# AdviceSlip

Uma aplicação ASP.NET Core que consome a API do Advice Slip para obter conselhos aleatórios, com funcionalidade de tradução integrada.

## 📋 Sobre o Projeto

Este projeto é uma solução .NET 9.0 que fornece acesso a conselhos aleatórios através da [Advice Slip API](https://api.adviceslip.com/), com suporte para tradução de conteúdo utilizando LibreTranslate.

## 🏗️ Arquitetura

A solução está organizada em três projetos principais:

### AdviceSlip.Api
API REST desenvolvida em ASP.NET Core que expõe endpoints para consumo dos conselhos.

### AdviceSlip.Lib
Biblioteca de classes contendo:
- **Services**: Serviços de lógica de negócio e integração com APIs externas
- **Configuration**: Classes de configuração e setup do projeto

### AdviceSlip.Console
Aplicação console para testes e execução direta das funcionalidades.

## 🚀 Tecnologias Utilizadas

- **.NET 9.0**
- **C# 13.0**
- **ASP.NET Core**
- **Razor Pages**
- **Docker & Docker Compose**

## 📦 Pré-requisitos

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Docker](https://www.docker.com/) (opcional, para execução em container)
- **LibreTranslate**: É necessário instalar ou criar uma conta no [LibreTranslate](https://github.com/rohilabs/libretranslate) para ter acesso à API de tradução.

## 🔧 Configuração

### LibreTranslate API

1. Acesse https://github.com/rohilabs/libretranslate
2. Siga as instruções para instalação local ou crie uma conta em um serviço hospedado
3. Configure a URL da API no arquivo `appsettings.json`

### Configuração Local

1. Clone o repositório