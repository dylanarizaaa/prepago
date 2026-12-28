#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

# ----------------------
# FASE BASE
# ----------------------
FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# ----------------------
# FASE BUILD
# ----------------------
FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
WORKDIR /src

# ✅ 1. Copiar NuGet.config desde la raíz del contexto
COPY ["NuGet.config", "./"]

# ✅ 2. Copiar los .csproj
COPY ["Prepago/Saldos/1.SaldosServicios/1.SaldosServicios.csproj", "Prepago/Saldos/1.SaldosServicios/"]
COPY ["Prepago/Saldos/2.SaldosContratosDatos/2.SaldosContratosDatos.csproj", "Prepago/Saldos/2.SaldosContratosDatos/"]
COPY ["Prepago/Saldos/5.SaldosConfiguracion/5.SaldosConfiguracion.csproj", "Prepago/Saldos/5.SaldosConfiguracion/"]
COPY ["Prepago/Saldos/3.SaldosNegocio/3.SaldosNegocio.csproj", "Prepago/Saldos/3.SaldosNegocio/"]
COPY ["Prepago/Saldos/4.SaldosDatos/4.SaldosDatos.csproj", "Prepago/Saldos/4.SaldosDatos/"]
COPY ["Prepago/Saldos/6.SaldosTransversal/6.SaldosTransversal.csproj", "Prepago/Saldos/6.SaldosTransversal/"]

# ✅ 3. Restore usando el config explícitamente
RUN dotnet restore "Prepago/Saldos/1.SaldosServicios/1.SaldosServicios.csproj" \
    --configfile /src/NuGet.config

# ✅ 4. Copiar el resto del código
COPY . .

WORKDIR "/src/Prepago/Saldos/1.SaldosServicios"
RUN dotnet build "1.SaldosServicios.csproj" -c Release -o /app/build

# ----------------------
# FASE PUBLISH
# ----------------------
FROM build AS publish
RUN dotnet publish "1.SaldosServicios.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# ----------------------
# FASE FINAL
# ----------------------
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "1.SaldosServicios.dll"]