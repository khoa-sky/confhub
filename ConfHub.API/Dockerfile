# ── Giai đoạn 1: Build (có SDK .NET 10, nặng) ──
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

# Chép các file .csproj trước để tận dụng Docker layer cache cho bước restore
COPY ["ConfHub.API/ConfHub.API.csproj", "ConfHub.API/"]
COPY ["ConfHub.Application/ConfHub.Application.csproj", "ConfHub.Application/"]
COPY ["ConfHub.Domain/ConfHub.Domain.csproj", "ConfHub.Domain/"]
COPY ["ConfHub.Infrastructure/ConfHub.Infrastructure.csproj", "ConfHub.Infrastructure/"]

RUN dotnet restore "ConfHub.API/ConfHub.API.csproj"

# Chép mã nguồn của 4 tầng và publish bản Release
COPY ConfHub.Domain/ ConfHub.Domain/
COPY ConfHub.Application/ ConfHub.Application/
COPY ConfHub.Infrastructure/ ConfHub.Infrastructure/
COPY ConfHub.API/ ConfHub.API/

RUN dotnet publish "ConfHub.API/ConfHub.API.csproj" \
    -c Release -o /app/publish --no-restore

# ── Giai đoạn 2: Runtime (chỉ aspnet:10.0-alpine, image nhẹ < 200 MB) ──
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "ConfHub.API.dll"]
