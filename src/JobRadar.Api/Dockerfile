# Build context: repository root (needs JobRadar.Contracts).
#   az acr build -r <acr> -t jobradar-api:<tag> -f src/JobRadar.Api/Dockerfile .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/JobRadar.Contracts/JobRadar.Contracts.csproj src/JobRadar.Contracts/
COPY src/JobRadar.Api/JobRadar.Api.csproj src/JobRadar.Api/
RUN dotnet restore src/JobRadar.Api/JobRadar.Api.csproj
COPY src/ src/
RUN dotnet publish src/JobRadar.Api/JobRadar.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
# .NET images listen on 8080 by default (ASPNETCORE_HTTP_PORTS) and run as non-root.
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "JobRadar.Api.dll"]
