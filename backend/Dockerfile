# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

COPY BarcodeTracking.sln .
COPY src/BarcodeTracking.API/BarcodeTracking.API.csproj src/BarcodeTracking.API/
COPY src/BarcodeTracking.Application/BarcodeTracking.Application.csproj src/BarcodeTracking.Application/
COPY src/BarcodeTracking.Domain/BarcodeTracking.Domain.csproj src/BarcodeTracking.Domain/
COPY src/BarcodeTracking.Infrastructure/BarcodeTracking.Infrastructure.csproj src/BarcodeTracking.Infrastructure/
RUN dotnet restore src/BarcodeTracking.API/BarcodeTracking.API.csproj

COPY src/ src/
RUN dotnet publish src/BarcodeTracking.API/BarcodeTracking.API.csproj \
    -c Release \
    -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

RUN mkdir -p /app/data

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080

ENTRYPOINT ["dotnet", "BarcodeTracking.API.dll"]
