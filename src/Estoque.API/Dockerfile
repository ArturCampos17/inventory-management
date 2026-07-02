FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/Estoque.Domain/*.csproj src/Estoque.Domain/
COPY src/Estoque.Application/*.csproj src/Estoque.Application/
COPY src/Estoque.Infrastructure/*.csproj src/Estoque.Infrastructure/
COPY src/Estoque.API/*.csproj src/Estoque.API/
RUN dotnet restore src/Estoque.API/Estoque.API.csproj

COPY src/ src/
WORKDIR /src/src/Estoque.API
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Estoque.API.dll"]
