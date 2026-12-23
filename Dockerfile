
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy project file
COPY ["FreshMart.csproj", "./"]

# Restore dependencies
RUN dotnet restore "FreshMart.csproj"

# Copy remaining files
COPY . .

# Publish application
RUN dotnet publish "FreshMart.csproj" -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0

WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "FreshMart.dll"]
