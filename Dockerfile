# Use the official .NET 9 SDK image for build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build-env
WORKDIR /app

# Copy csproj and restore as distinct layers
COPY Portal.WebApi/Portal.WebApi.csproj ./
RUN dotnet restore

# Copy everything else and build
COPY Portal.WebApi/ ./
RUN dotnet publish -c Release -o out

# Build runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build-env /app/out .

# Set environment variable to bind to all interfaces
ENV ASPNETCORE_URLS=http://+:80

# Expose port 80
EXPOSE 80

# Start the app
ENTRYPOINT ["dotnet", "Portal.WebApi.dll"]