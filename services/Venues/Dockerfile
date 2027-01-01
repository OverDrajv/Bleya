FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base

USER root
RUN apt-get update \
    && apt-get install -y --no-install-recommends postgresql-client curl \
    && rm -rf /var/lib/apt/lists/*

USER $APP_UID
WORKDIR /app

EXPOSE 8080
EXPOSE 8081


FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build

ARG BUILD_CONFIGURATION=Release

WORKDIR /src

COPY ["services/Venues/Venues.csproj", "services/Venues/"]

RUN dotnet restore "services/Venues/Venues.csproj"

COPY . .

WORKDIR "/src/services/Venues"

RUN dotnet build "./Venues.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/build


FROM build AS publish

ARG BUILD_CONFIGURATION=Release

RUN dotnet publish "./Venues.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    /p:UseAppHost=false


FROM base AS final

WORKDIR /app

COPY --from=publish /app/publish .

COPY --from=build /src/services/Venues/Import/import.sql ./Import/import.sql
COPY --from=build /src/services/Venues/Scripts ./Scripts

ENTRYPOINT ["dotnet", "Venues.dll"]
