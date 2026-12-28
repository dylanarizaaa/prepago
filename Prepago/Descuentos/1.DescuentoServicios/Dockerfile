# Fase base
FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Fase de compilación
FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
WORKDIR /src

# 1. Copiar el archivo de configuración de NuGet primero
# Asumiendo que NuGet.config está en la raíz de tu solución o junto al Dockerfile
COPY ["NuGet.config", "./"]

# 2. Copiar los archivos de proyecto (.csproj) manteniendo la estructura
COPY ["Prepago/Descuentos/1.DescuentoServicios/1.DescuentoServicios.csproj", "Prepago/Descuentos/1.DescuentoServicios/"]
COPY ["Prepago/Descuentos/2.DescuentoContratoDatos/2.DescuentoContratosDatos.csproj", "Prepago/Descuentos/2.DescuentoContratoDatos/"]
COPY ["Prepago/Descuentos/5.DescuentoConfiguracion/5.DescuentoConfiguracion.csproj", "Prepago/Descuentos/5.DescuentoConfiguracion/"]
COPY ["Prepago/Descuentos/3.DescuentoNegocio/3.DescuentoNegocio.csproj", "Prepago/Descuentos/3.DescuentoNegocio/"]
COPY ["Prepago/Descuentos/4.DescuentoDatos/4.DescuentoDatos.csproj", "Prepago/Descuentos/4.DescuentoDatos/"]
COPY ["Prepago/Descuentos/6.DescuentoTransversal/6.DescuentoTransversal.csproj", "Prepago/Descuentos/6.DescuentoTransversal/"]

# 3. Restaurar usando el archivo de configuración específico
RUN dotnet restore "Prepago/Descuentos/1.DescuentoServicios/1.DescuentoServicios.csproj" --configfile NuGet.config

# 4. Copiar el resto del código y compilar
COPY . .
WORKDIR "/src/Prepago/Descuentos/1.DescuentoServicios"
RUN dotnet build "1.DescuentoServicios.csproj" -c Release -o /app/build

# Fase de publicación
FROM build AS publish
RUN dotnet publish "1.DescuentoServicios.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Fase final
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "1.DescuentoServicios.dll"]