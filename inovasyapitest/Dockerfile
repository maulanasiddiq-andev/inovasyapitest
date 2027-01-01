# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies first for better layer caching
COPY inovasyapitest.csproj ./
RUN dotnet restore inovasyapitest.csproj

# Copy the rest of the project files and publish
COPY . ./
RUN dotnet publish inovasyapitest.csproj -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

# Expose port 8080 (default non-root HTTP port in .NET 8/9 containers)
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "inovasyapitest.dll"]