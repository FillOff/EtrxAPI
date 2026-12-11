FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/Etrx.Core/Etrx.Core.Application/Etrx.Core.Application.csproj src/Etrx.Core/Etrx.Core.Application/
COPY src/Etrx.Core/Etrx.Core.Domain/Etrx.Core.Domain.csproj src/Etrx.Core/Etrx.Core.Domain/
COPY src/Etrx.Core/Etrx.Core.Infrastructure/Etrx.Core.Infrastructure.csproj src/Etrx.Core/Etrx.Core.Infrastructure/
COPY src/Etrx.Loaders/Etrx.Loaders.IoiCodeforces/Etrx.Loaders.IoiCodeforces.Api/Etrx.Loaders.IoiCodeforces.Api.csproj src/Etrx.Loaders/Etrx.Loaders.IoiCodeforces/Etrx.Loaders.IoiCodeforces.Api/
COPY src/Etrx.Loaders/Etrx.Loaders.IoiCodeforces/Etrx.Loaders.IoiCodeforces.Application/Etrx.Loaders.IoiCodeforces.Application.csproj src/Etrx.Loaders/Etrx.Loaders.IoiCodeforces/Etrx.Loaders.IoiCodeforces.Application/
COPY src/Etrx.Loaders/Etrx.Loaders.IoiCodeforces/Etrx.Loaders.IoiCodeforces.Domain/Etrx.Loaders.IoiCodeforces.Domain.csproj src/Etrx.Loaders/Etrx.Loaders.IoiCodeforces/Etrx.Loaders.IoiCodeforces.Domain/
COPY src/Etrx.Loaders/Etrx.Loaders.IoiCodeforces/Etrx.Loaders.IoiCodeforces.Infrastructure/Etrx.Loaders.IoiCodeforces.Infrastructure.csproj src/Etrx.Loaders/Etrx.Loaders.IoiCodeforces/Etrx.Loaders.IoiCodeforces.Infrastructure/

RUN dotnet restore src/Etrx.Loaders/Etrx.Loaders.IoiCodeforces/Etrx.Loaders.IoiCodeforces.Api/Etrx.Loaders.IoiCodeforces.Api.csproj

COPY src/Etrx.Core/Etrx.Core.Application/ src/Etrx.Core/Etrx.Core.Application/
COPY src/Etrx.Core/Etrx.Core.Domain/ src/Etrx.Core/Etrx.Core.Domain/
COPY src/Etrx.Core/Etrx.Core.Infrastructure/ src/Etrx.Core/Etrx.Core.Infrastructure/
COPY src/Etrx.Loaders/Etrx.Loaders.IoiCodeforces/ src/Etrx.Loaders/Etrx.Loaders.IoiCodeforces/
RUN dotnet publish src/Etrx.Loaders/Etrx.Loaders.IoiCodeforces/Etrx.Loaders.IoiCodeforces.Api/Etrx.Loaders.IoiCodeforces.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

RUN apt-get update \
    && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*

EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Etrx.Loaders.IoiCodeforces.Api.dll"]
