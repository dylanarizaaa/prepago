# Consulte https://aka.ms/customizecontainer para aprender a personalizar su contenedor

# ----------------------
# FASE BASE
# ----------------------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# ----------------------
# FASE BUILD
# ----------------------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# ✅ 1. Copiar NuGet.config primero (desde la raíz del contexto)
COPY ["NuGet.config", "./"]

# ✅ 2. Copiar los .csproj manteniendo estructura
COPY ["Prepago/CajaInter/1.CajaInterServicios/1.CajaInterServicios.csproj", "Prepago/CajaInter/1.CajaInterServicios/"]
COPY ["Prepago/CajaInter/2.CajaInterContratosDatos/2.CajaInterContratosDatos.csproj", "Prepago/CajaInter/2.CajaInterContratosDatos/"]
COPY ["Prepago/CajaInter/5.CajaInterConfiguracion/5.CajaInterConfiguracion.csproj", "Prepago/CajaInter/5.CajaInterConfiguracion/"]
COPY ["Prepago/CajaInter/3.CajaInterNegocio/3.CajaInterNegocio.csproj", "Prepago/CajaInter/3.CajaInterNegocio/"]
COPY ["Prepago/CajaInter/4.CajaInterDatos/4.CajaInterDatos.csproj", "Prepago/CajaInter/4.CajaInterDatos/"]
COPY ["Prepago/CajaInter/6.CajaInterTransversal/6.CajaInterTransversal.csproj", "Prepago/CajaInter/6.CajaInterTransversal/"]

# ✅ 3. Restore usando el config explícitamente
RUN dotnet restore "Prepago/CajaInter/1.CajaInterServicios/1.CajaInterServicios.csproj" \
    --configfile /src/NuGet.config

# ✅ 4. Copiar el resto del código
COPY . .

WORKDIR "/src/Prepago/CajaInter/1.CajaInterServicios"
RUN dotnet build "1.CajaInterServicios.csproj" -c $BUILD_CONFIGURATION -o /app/build

# ----------------------
# FASE PUBLISH
# ----------------------
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "1.CajaInterServicios.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    /p:UseAppHost=false

# ----------------------
# FASE FINAL
# ----------------------
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "1.CajaInterServicios.dll"]