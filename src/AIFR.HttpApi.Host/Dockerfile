FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/AIFR.HttpApi.Host/AIFR.HttpApi.Host.csproj", "src/AIFR.HttpApi.Host/"]
COPY ["src/AIFR.Application/AIFR.Application.csproj", "src/AIFR.Application/"]
COPY ["src/AIFR.Domain/AIFR.Domain.csproj", "src/AIFR.Domain/"]
COPY ["src/AIFR.Domain.Shared/AIFR.Domain.Shared.csproj", "src/AIFR.Domain.Shared/"]
COPY ["src/AIFR.EntityFrameworkCore/AIFR.EntityFrameworkCore.csproj", "src/AIFR.EntityFrameworkCore/"]
COPY ["src/AIFR.Application.Contracts/AIFR.Application.Contracts.csproj", "src/AIFR.Application.Contracts/"]
COPY . .
WORKDIR "/src/src/AIFR.HttpApi.Host"
RUN dotnet restore "./AIFR.HttpApi.Host.csproj"
RUN dotnet build "./AIFR.HttpApi.Host.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./AIFR.HttpApi.Host.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
  CMD wget --no-verbose --tries=1 --spider http://localhost:8080/health-status || exit 1

ENTRYPOINT ["dotnet", "AIFR.HttpApi.Host.dll"]