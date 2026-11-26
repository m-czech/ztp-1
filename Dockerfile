# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ProductsApi.slnx ./
COPY src/Products.Api/Products.Api.csproj src/Products.Api/
COPY src/Products.Business/Products.Business.csproj src/Products.Business/
COPY src/Products.DataAccess/Products.DataAccess.csproj src/Products.DataAccess/
COPY tests/Products.IntegrationTests/Products.IntegrationTests.csproj tests/Products.IntegrationTests/
RUN dotnet restore ProductsApi.slnx

COPY . .
RUN dotnet build ProductsApi.slnx -c Release --no-restore

FROM build AS test
ENTRYPOINT ["dotnet", "test", "ProductsApi.slnx", "-c", "Release", "--no-build", "--logger", "console;verbosity=normal"]

FROM build AS publish
RUN dotnet publish src/Products.Api/Products.Api.csproj -c Release --no-build -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Products.Api.dll"]
