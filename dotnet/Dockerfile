# ============================================================
# Hello World Container (.NET) - Dockerfile
# Multi-stage build: compila y empaqueta la aplicación C#
# ============================================================

# --- Stage 1: Build ---
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY HelloWorldContainer.csproj .
RUN dotnet restore

COPY . .
RUN dotnet publish -c Release -o /app/publish

# --- Stage 2: Runtime ---
FROM mcr.microsoft.com/dotnet/runtime:8.0

LABEL maintainer="gen-ai-alex"
LABEL description="Hello World Container (.NET) - Lectura de datos de Clientes"

WORKDIR /app
COPY --from=build /app/publish .

CMD ["dotnet", "HelloWorldContainer.dll"]
