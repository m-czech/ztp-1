# syntax=docker/dockerfile:1

# ---------- build: restore and compile the whole solution ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files first so the restore layer is cached until dependencies change.
COPY ProductsApi.slnx ./
COPY src/Products.Api/Products.Api.csproj src/Products.Api/
COPY src/Products.Business/Products.Business.csproj src/Products.Business/
COPY src/Products.DataAccess/Products.DataAccess.csproj src/Products.DataAccess/
COPY tests/Products.IntegrationTests/Products.IntegrationTests.csproj tests/Products.IntegrationTests/
RUN dotnet restore ProductsApi.slnx

COPY . .
RUN dotnet build ProductsApi.slnx -c Release --no-restore

# ---------- test: runs the integration tests (docker compose run --rm tests) ----------
FROM build AS test
ENTRYPOINT ["dotnet", "test", "ProductsApi.slnx", "-c", "Release", "--no-build", "--logger", "console;verbosity=normal"]

# ---------- publish ----------
FROM build AS publish
RUN dotnet publish src/Products.Api/Products.Api.csproj -c Release --no-build -o /app/publish

# ---------- final: runtime image with the API only ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Products.Api.dll"]
