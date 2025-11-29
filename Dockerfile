# Use the official .NET 9 SDK image for build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build-env
WORKDIR /app

# Copy all csproj files and restore as distinct layers
# This allows Docker to cache the restore step
COPY Portal.Shared/Portal.Shared.csproj ./Portal.Shared/
COPY Portal.Domain/Portal.Domain.csproj ./Portal.Domain/
COPY Portal.Application/Portal.Application.csproj ./Portal.Application/
COPY Portal.Infrastructure/Portal.Infrastructure.csproj ./Portal.Infrastructure/
COPY Portal.WebApi/Portal.WebApi.csproj ./Portal.WebApi/

# Restore all projects
RUN dotnet restore ./Portal.WebApi/Portal.WebApi.csproj

# Copy everything else and build
COPY Portal.Shared/ ./Portal.Shared/
COPY Portal.Domain/ ./Portal.Domain/
COPY Portal.Application/ ./Portal.Application/
COPY Portal.Infrastructure/ ./Portal.Infrastructure/
COPY Portal.WebApi/ ./Portal.WebApi/

# Publish the WebApi project
WORKDIR /app/Portal.WebApi
RUN dotnet publish -c Release -o out

# Build runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build-env /app/Portal.WebApi/out .

# Set environment variable to bind to all interfaces
ENV ASPNETCORE_URLS=http://+:80
ENV ASPNETCORE_ENVIRONMENT=Production

# Expose port 80
EXPOSE 80

# Start the app
ENTRYPOINT ["dotnet", "Portal.WebApi.dll"]