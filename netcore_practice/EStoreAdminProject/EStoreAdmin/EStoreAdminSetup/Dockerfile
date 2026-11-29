# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# Depending on the operating system of the host machines(s) that will build or run the containers, the image specified in the FROM statement may need to be changed.
# For more information, please see https://aka.ms/containercompat

# This stage is used when running from VS in fast mode (Default for Debug configuration)
#FROM mcr.microsoft.com/dotnet/aspnet:8.0-windowsservercore-ltsc2019 AS base
#USER ContainerUser
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
#USER app
USER root
WORKDIR /app
EXPOSE 8080


# This stage is used to build the service project
#FROM mcr.microsoft.com/dotnet/sdk:8.0-windowsservercore-ltsc2019 AS build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["EStoreAdmin/EStoreAdminSetup/EStoreAdminSetup.csproj", "EStoreAdmin/EStoreAdminSetup/"]
COPY ["CatalogModel/CatalogModel.csproj", "CatalogModel/"]
COPY ["CatalogRepository/CatalogRepository.csproj", "CatalogRepository/"]
COPY ["CatalogService/CatalogService.csproj", "CatalogService/"]
RUN dotnet restore "./EStoreAdmin/EStoreAdminSetup/EStoreAdminSetup.csproj"
COPY . .
WORKDIR "/src/EStoreAdmin/EStoreAdminSetup"
#RUN dotnet build "./EStoreAdminSetup.csproj" -c %BUILD_CONFIGURATION% -o /app/build
RUN dotnet build "./EStoreAdminSetup.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
#RUN dotnet publish "./EStoreAdminSetup.csproj" -c %BUILD_CONFIGURATION% -o /app/publish /p:UseAppHost=false
RUN dotnet publish "./EStoreAdminSetup.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EStoreAdminSetup.dll"]