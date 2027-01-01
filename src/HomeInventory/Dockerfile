# syntax=docker/dockerfile:1@sha256:572cebbc2b15e6f84c077742952674889cb63cd5e9b80abdffcbe587b6f19183
#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.
#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# MinVer reads the version from git tags, but the build context has no git repository.
ARG VERSION=0.0.0-local

FROM mcr.microsoft.com/dotnet/aspnet:11.0@sha256:7307feb1b08419ff3d001b9f0280fbc090f5ec31f8de3caddac5b460e9e284a9 AS base
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=80
# The collector cannot call the wildcard address that the app listens on.
ENV HealthChecksUI__HealthChecks__SampleCheck__Uri=http://localhost/health
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:11.0@sha256:d50f6bd1a60bcc7a16eb0ea542e5663a7ddba5308a35f106c53e5c4465873831 AS build
WORKDIR /src
COPY ["global.json", "Directory.Packages.props", "Directory.Build.props", "./"]
COPY --parents ["**/*.csproj", "**/packages.lock.json", "./"]
RUN dotnet restore --locked-mode "HomeInventory.Api/HomeInventory.Api.csproj"
COPY . .
ARG VERSION
ENV MinVerVersionOverride=$VERSION
WORKDIR "/src/HomeInventory.Api"
RUN dotnet build "HomeInventory.Api.csproj" -c Release --no-restore -o /app/build

FROM build AS publish
# The project publishes a container image by default. Here only the files are needed.
RUN dotnet publish "HomeInventory.Api.csproj" -c Release --no-restore -o /app/publish -p:UseAppHost=false -p:PublishProfile=

FROM base AS final
ARG VERSION
LABEL org.opencontainers.image.title="HomeInventory"
LABEL org.opencontainers.image.description="Inventory management for home"
LABEL org.opencontainers.image.version=$VERSION
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "HomeInventory.Api.dll"]
