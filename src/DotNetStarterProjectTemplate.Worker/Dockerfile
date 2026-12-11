# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:11.0-resolute-chiseled-extra AS base
USER $APP_UID
WORKDIR /app

# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["src/Directory.Build.props", "src/"]
COPY ["src/Directory.Packages.props", "src/"]

COPY ["src/DotNetStarterProjectTemplate.Worker/packages.lock.json", "src/DotNetStarterProjectTemplate.Worker/"]
COPY ["src/DotNetStarterProjectTemplate.Worker/DotNetStarterProjectTemplate.Worker.csproj", "src/DotNetStarterProjectTemplate.Worker/"]

COPY ["src/DotNetStarterProjectTemplate.Application/DotNetStarterProjectTemplate.Application.csproj", "src/DotNetStarterProjectTemplate.Application/"]
COPY ["src/DotNetStarterProjectTemplate.Application/packages.lock.json", "src/DotNetStarterProjectTemplate.Application/"]

COPY ["src/DotNetStarterProjectTemplate.ServiceDefaults/packages.lock.json", "src/DotNetStarterProjectTemplate.ServiceDefaults/"]
COPY ["src/DotNetStarterProjectTemplate.ServiceDefaults/DotNetStarterProjectTemplate.ServiceDefaults.csproj", "src/DotNetStarterProjectTemplate.ServiceDefaults/"]

RUN dotnet restore "./src/DotNetStarterProjectTemplate.Worker/DotNetStarterProjectTemplate.Worker.csproj"
COPY . .
WORKDIR "/src/src/DotNetStarterProjectTemplate.Worker"
RUN dotnet build "./DotNetStarterProjectTemplate.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./DotNetStarterProjectTemplate.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DotNetStarterProjectTemplate.Worker.dll"]
