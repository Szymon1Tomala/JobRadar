# Build context: repository root (needs JobRadar.Contracts).
#   az acr build -r <acr> -t jobradar-fetcher:<tag> -f src/JobRadar.Fetcher/Dockerfile .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/JobRadar.Contracts/JobRadar.Contracts.csproj src/JobRadar.Contracts/
COPY src/JobRadar.Fetcher/JobRadar.Fetcher.csproj src/JobRadar.Fetcher/
RUN dotnet restore src/JobRadar.Fetcher/JobRadar.Fetcher.csproj
COPY src/ src/
RUN dotnet publish src/JobRadar.Fetcher/JobRadar.Fetcher.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
ENTRYPOINT ["dotnet", "JobRadar.Fetcher.dll"]
