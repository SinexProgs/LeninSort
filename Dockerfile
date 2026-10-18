FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["DockerAppLeninSort.csproj", "./"]
RUN dotnet restore "DockerAppLeninSort.csproj"
COPY . .
WORKDIR "/src/"
RUN dotnet build "./DockerAppLeninSort.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
COPY mushrooms.txt ./mushrooms.txt
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./DockerAppLeninSort.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DockerAppLeninSort.dll"]
