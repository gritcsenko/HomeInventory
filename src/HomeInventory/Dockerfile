# syntax=docker/dockerfile:1
#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.
#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=80
# The collector cannot call the wildcard address that the app listens on.
ENV HealthChecksUI__HealthChecks__SampleCheck__Uri=http://localhost/health
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY ["global.json", "Directory.Packages.props", "Directory.Build.props", "./"]
COPY --parents ["**/*.csproj", "**/packages.lock.json", "./"]
RUN dotnet restore --locked-mode "HomeInventory.Api/HomeInventory.Api.csproj"
COPY . .
WORKDIR "/src/HomeInventory.Api"
RUN dotnet build "HomeInventory.Api.csproj" -c Release --no-restore -o /app/build

FROM build AS publish
# The project publishes a container image by default. Here only the files are needed.
RUN dotnet publish "HomeInventory.Api.csproj" -c Release --no-restore -o /app/publish -p:UseAppHost=false -p:PublishProfile=

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "HomeInventory.Api.dll"]
