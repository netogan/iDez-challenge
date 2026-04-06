FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj files and restore
COPY src/Domain/iDez.Domain.csproj src/Domain/
COPY src/SharedKernel/iDez.SharedKernel.csproj src/SharedKernel/
COPY src/Application/iDez.Application.csproj src/Application/
COPY src/Infrastructure/iDez.Infrastructure.csproj src/Infrastructure/
COPY src/Api/iDez.Api.csproj src/Api/
COPY iDez.sln .
COPY tests/UnitTests/iDez.UnitTests.csproj tests/UnitTests/
COPY tests/IntegrationTests/iDez.IntegrationTests.csproj tests/IntegrationTests/
RUN dotnet restore

# Copy everything and build
COPY . .
RUN dotnet build -c Release --no-restore

# Run tests
RUN dotnet test -c Release --no-build --verbosity normal

# Publish
FROM build AS publish
RUN dotnet publish src/Api/iDez.Api.csproj -c Release --no-build -o /app/publish

# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=publish /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "iDez.Api.dll"]
