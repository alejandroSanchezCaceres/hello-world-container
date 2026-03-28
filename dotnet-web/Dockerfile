# ============================================================
# Hello World Container (Web) - ASP.NET 8
# Multi-stage build
# ============================================================

# --- Stage 1: Build ---
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY HelloWorldContainerWeb.csproj .
RUN dotnet restore

COPY . .
RUN dotnet publish -c Release -o /app/publish

# --- Stage 2: Runtime ---
FROM mcr.microsoft.com/dotnet/aspnet:8.0

LABEL maintainer="gen-ai-alex"
LABEL description="Hello World Container (Web) - ASP.NET 8"

WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080

CMD ["dotnet", "HelloWorldContainerWeb.dll"]
