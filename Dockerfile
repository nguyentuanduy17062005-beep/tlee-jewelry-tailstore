FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY backend/Tailstore.API/Tailstore.API.csproj backend/Tailstore.API/
RUN dotnet restore backend/Tailstore.API/Tailstore.API.csproj

COPY backend/Tailstore.API/ backend/Tailstore.API/
RUN dotnet publish backend/Tailstore.API/Tailstore.API.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .
COPY *.html /app/frontend/
COPY assets/ /app/frontend/assets/

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Tailstore.API.dll"]
