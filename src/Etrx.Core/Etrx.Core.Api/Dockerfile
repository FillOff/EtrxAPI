FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/Etrx.Core/Etrx.Core.Api/Etrx.Core.Api.csproj src/Etrx.Core/Etrx.Core.Api/
COPY src/Etrx.Core/Etrx.Core.Application/Etrx.Core.Application.csproj src/Etrx.Core/Etrx.Core.Application/
COPY src/Etrx.Core/Etrx.Core.Domain/Etrx.Core.Domain.csproj src/Etrx.Core/Etrx.Core.Domain/
COPY src/Etrx.Core/Etrx.Core.Infrastructure/Etrx.Core.Infrastructure.csproj src/Etrx.Core/Etrx.Core.Infrastructure/

RUN dotnet restore src/Etrx.Core/Etrx.Core.Api/Etrx.Core.Api.csproj

COPY src/Etrx.Core/ src/Etrx.Core/
RUN dotnet publish src/Etrx.Core/Etrx.Core.Api/Etrx.Core.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

RUN apt-get update \
    && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*

EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Etrx.Core.Api.dll"]
