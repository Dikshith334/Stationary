FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8443

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY NuGet.Config ./
COPY Stationary.slnx ./
COPY src/Stationary.DMO/Stationary.DMO.csproj src/Stationary.DMO/
COPY src/Stationary.DTO/Stationary.DTO.csproj src/Stationary.DTO/
COPY src/Stationary.Context/Stationary.Context.csproj src/Stationary.Context/
COPY src/Stationary.ServiceHub/Stationary.ServiceHub.csproj src/Stationary.ServiceHub/
RUN dotnet restore Stationary.slnx --configfile NuGet.Config

COPY . .
RUN dotnet publish src/Stationary.ServiceHub/Stationary.ServiceHub.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Stationary.ServiceHub.dll"]
