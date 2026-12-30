# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY SpeedoBusTrackingSystem.csproj ./
RUN dotnet restore SpeedoBusTrackingSystem.csproj

COPY . ./
RUN dotnet publish SpeedoBusTrackingSystem.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish ./

ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 10000

# Render provides PORT at runtime; 10000 is the fallback
CMD ["sh", "-c", "exec dotnet SpeedoBusTrackingSystem.dll --urls http://0.0.0.0:${PORT:-10000}"]
