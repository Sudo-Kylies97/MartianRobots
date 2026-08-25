FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/MartianRobots/MartianRobots.csproj src/MartianRobots/
RUN dotnet restore src/MartianRobots/MartianRobots.csproj

COPY src/MartianRobots/ src/MartianRobots/
RUN dotnet publish src/MartianRobots/MartianRobots.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/runtime:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MartianRobots.dll"]
