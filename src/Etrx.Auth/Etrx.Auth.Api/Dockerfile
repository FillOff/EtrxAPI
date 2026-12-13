FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/Etrx.Auth/Etrx.Auth.Api/Etrx.Auth.Api.csproj src/Etrx.Auth/Etrx.Auth.Api/
COPY src/Etrx.Auth/Etrx.Auth.Application/Etrx.Auth.Application.csproj src/Etrx.Auth/Etrx.Auth.Application/
COPY src/Etrx.Auth/Etrx.Auth.Domain/Etrx.Auth.Domain.csproj src/Etrx.Auth/Etrx.Auth.Domain/
COPY src/Etrx.Auth/Etrx.Auth.Infrastructure/Etrx.Auth.Infrastructure.csproj src/Etrx.Auth/Etrx.Auth.Infrastructure/

RUN dotnet restore src/Etrx.Auth/Etrx.Auth.Api/Etrx.Auth.Api.csproj

COPY src/Etrx.Auth/ src/Etrx.Auth/
RUN dotnet publish src/Etrx.Auth/Etrx.Auth.Api/Etrx.Auth.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

RUN apt-get update \
    && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*

EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Etrx.Auth.Api.dll"]
