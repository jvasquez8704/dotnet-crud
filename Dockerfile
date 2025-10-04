# Usa la imagen oficial de .NET 8.0 SDK para construir la aplicación
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build-env
WORKDIR /app

# Copia los archivos de proyecto y restaura las dependencias
COPY *.csproj ./
RUN dotnet restore

# Copia todo el código fuente y construye la aplicación
COPY . ./
RUN dotnet publish StudentCRUD.csproj -c Release -o out

# Usa la imagen runtime de .NET 8.0 para ejecutar la aplicación
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build-env /app/out .

# Expone el puerto 80
EXPOSE 80

# Define el punto de entrada
ENTRYPOINT ["dotnet", "StudentCRUD.dll"]