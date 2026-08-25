FROM mcr.microsoft.com/dotnet/sdk:8.0 AS restore
WORKDIR /src

COPY MartianRobots.sln ./
COPY src/MartianRobots/MartianRobots.csproj src/MartianRobots/
COPY tests/MartianRobots.Tests/MartianRobots.Tests.csproj tests/MartianRobots.Tests/
RUN dotnet restore MartianRobots.sln

COPY src/MartianRobots/ src/MartianRobots/
COPY tests/MartianRobots.Tests/ tests/MartianRobots.Tests/

FROM restore AS test
RUN dotnet test MartianRobots.sln \
    --configuration Release \
    --no-restore

FROM test AS publish
RUN dotnet publish src/MartianRobots/MartianRobots.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/runtime:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MartianRobots.dll"]
