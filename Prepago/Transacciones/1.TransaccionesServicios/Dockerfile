#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
WORKDIR /src

# ✅ 1) Copiar NuGet.config primero (desde la raíz del contexto de build)
COPY ["NuGet.config", "./"]

# ✅ 2) Copiar los .csproj manteniendo estructura
COPY ["Prepago/Transacciones/1.TransaccionesServicios/1.TransaccionesServicios.csproj", "Prepago/Transacciones/1.TransaccionesServicios/"]
COPY ["Prepago/Transacciones/2.TransaccionesContratosDatos/2.TransaccionesContratosDatos.csproj", "Prepago/Transacciones/2.TransaccionesContratosDatos/"]
COPY ["Prepago/Transacciones/5.TransaccionesConfiguracion/5.TransaccionesConfiguracion.csproj", "Prepago/Transacciones/5.TransaccionesConfiguracion/"]
COPY ["Prepago/Transacciones/3.TransaccionesNegocio/3.TransaccionesNegocio.csproj", "Prepago/Transacciones/3.TransaccionesNegocio/"]
COPY ["Prepago/Transacciones/4.TransaccionesDatos/4.TransaccionesDatos.csproj", "Prepago/Transacciones/4.TransaccionesDatos/"]
COPY ["Prepago/Transacciones/6.TransaccionesTransversal/6.TransaccionesTransversal.csproj", "Prepago/Transacciones/6.TransaccionesTransversal/"]

# ✅ 3) Restore usando el config copiado
RUN dotnet restore "Prepago/Transacciones/1.TransaccionesServicios/1.TransaccionesServicios.csproj" --configfile /src/NuGet.config

# ✅ 4) Copiar el resto del código y compilar
COPY . .
WORKDIR "/src/Prepago/Transacciones/1.TransaccionesServicios"
RUN dotnet build "1.TransaccionesServicios.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "1.TransaccionesServicios.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "1.TransaccionesServicios.dll"]
