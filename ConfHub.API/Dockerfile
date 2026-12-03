# ── Stage 1: Build (.NET 10 SDK) ──
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

# Copy project files first to leverage Docker layer cache for dotnet restore
COPY ["ConfHub.API/ConfHub.API.csproj", "ConfHub.API/"]
COPY ["ConfHub.Application/ConfHub.Application.csproj", "ConfHub.Application/"]
COPY ["ConfHub.Domain/ConfHub.Domain.csproj", "ConfHub.Domain/"]
COPY ["ConfHub.Infrastructure/ConfHub.Infrastructure.csproj", "ConfHub.Infrastructure/"]

RUN dotnet restore "ConfHub.API/ConfHub.API.csproj"

# Copy source code across all 4 Clean Architecture layers and publish Release build
COPY ConfHub.Domain/ ConfHub.Domain/
COPY ConfHub.Application/ ConfHub.Application/
COPY ConfHub.Infrastructure/ ConfHub.Infrastructure/
COPY ConfHub.API/ ConfHub.API/

RUN dotnet publish "ConfHub.API/ConfHub.API.csproj" \
    -c Release -o /app/publish --no-restore

# ── Stage 2: Runtime (ASP.NET Core 10 Alpine lightweight image) ──
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

HEALTHCHECK --interval=15s --timeout=5s --retries=3 \
    CMD wget -qO- http://localhost:8080/healthz || exit 1

ENTRYPOINT ["dotnet", "ConfHub.API.dll"]
