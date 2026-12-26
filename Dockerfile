FROM mcr.microsoft.com/dotnet/sdk:10.0.405-noble AS build
WORKDIR /src

# The packages are a layer of their own: they are downloaded again only when the project file changes.
COPY university-schedule-api/university-schedule-api.csproj university-schedule-api/
RUN dotnet restore university-schedule-api/university-schedule-api.csproj

COPY university-schedule-api/ university-schedule-api/
RUN dotnet publish university-schedule-api/university-schedule-api.csproj \
    -c Release --no-restore -p:UseAppHost=false -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0.16-noble
WORKDIR /app
COPY --from=build /app .

# The API runs without root rights and may write only its logs.
RUN mkdir logs && chown "$APP_UID" logs
USER $APP_UID

EXPOSE 8080
ENTRYPOINT ["dotnet", "university-schedule-api.dll"]
