#See https://aka.ms/customizecontainer to learn how to customize your debug container 
# and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# ----------------------
# FASE BASE
# ----------------------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# ----------------------
# FASE BUILD
# ----------------------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# ✅ 1. Copiar NuGet.config desde la raíz del contexto
COPY ["NuGet.config", "./"]

# ✅ 2. Copiar los .csproj
COPY ["Prepago/Seguridad/1.SeguridadServicios/1.SeguridadServicios.csproj", "Prepago/Seguridad/1.SeguridadServicios/"]
COPY ["Prepago/Seguridad/2.SeguridadNegocio/2.SeguridadNegocio.csproj", "Prepago/Seguridad/2.SeguridadNegocio/"]
COPY ["Prepago/Seguridad/4.SeguridadTransversal/4.SeguridadTransversal.csproj", "Prepago/Seguridad/4.SeguridadTransversal/"]
COPY ["Prepago/Seguridad/3.SeguridadConfiguracion/3.SeguridadConfiguracion.csproj", "Prepago/Seguridad/3.SeguridadConfiguracion/"]

# ✅ 3. Restore usando el config explícitamente
RUN dotnet restore "Prepago/Seguridad/1.SeguridadServicios/1.SeguridadServicios.csproj" \
    --configfile /src/NuGet.config

# ✅ 4. Copiar el resto del código
COPY . .

WORKDIR "/src/Prepago/Seguridad/1.SeguridadServicios"
RUN dotnet build "1.SeguridadServicios.csproj" -c Release -o /app/build

# ----------------------
# FASE PUBLISH
# ----------------------
FROM build AS publish
RUN dotnet publish "1.SeguridadServicios.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# ----------------------
# FASE FINAL
# ----------------------
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "1.SeguridadServicios.dll"]