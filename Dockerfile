# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY UPG/UPG.csproj ./UPG/
RUN dotnet restore ./UPG/UPG.csproj

COPY UPG/ ./UPG/
WORKDIR /src/UPG
RUN dotnet publish UPG.csproj -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "UPG.dll"]
