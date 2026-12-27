FROM mcr.microsoft.com/dotnet/sdk:10.0.405-noble AS build
WORKDIR /src

# The packages are a layer of their own: they are downloaded again only when the project file changes.
COPY UniversityManagement.Api/UniversityManagement.Api.csproj UniversityManagement.Api/
RUN dotnet restore UniversityManagement.Api/UniversityManagement.Api.csproj

COPY UniversityManagement.Api/ UniversityManagement.Api/
RUN dotnet publish UniversityManagement.Api/UniversityManagement.Api.csproj \
    -c Release --no-restore -p:UseAppHost=false -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0.16-noble
WORKDIR /app
COPY --from=build /app .

# The API runs without root rights and may write only its logs.
RUN mkdir logs && chown "$APP_UID" logs
USER $APP_UID

EXPOSE 8080
ENTRYPOINT ["dotnet", "UniversityManagement.Api.dll"]
