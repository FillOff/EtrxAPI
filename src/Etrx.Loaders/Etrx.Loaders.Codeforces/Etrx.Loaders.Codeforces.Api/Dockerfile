FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/Etrx.Core/Etrx.Core.Application/Etrx.Core.Application.csproj src/Etrx.Core/Etrx.Core.Application/
COPY src/Etrx.Core/Etrx.Core.Domain/Etrx.Core.Domain.csproj src/Etrx.Core/Etrx.Core.Domain/
COPY src/Etrx.Core/Etrx.Core.Infrastructure/Etrx.Core.Infrastructure.csproj src/Etrx.Core/Etrx.Core.Infrastructure/
COPY src/Etrx.Loaders/Etrx.Loaders.Codeforces/Etrx.Loaders.Codeforces.Api/Etrx.Loaders.Codeforces.Api.csproj src/Etrx.Loaders/Etrx.Loaders.Codeforces/Etrx.Loaders.Codeforces.Api/
COPY src/Etrx.Loaders/Etrx.Loaders.Codeforces/Etrx.Loaders.Codeforces.Application/Etrx.Loaders.Codeforces.Application.csproj src/Etrx.Loaders/Etrx.Loaders.Codeforces/Etrx.Loaders.Codeforces.Application/
COPY src/Etrx.Loaders/Etrx.Loaders.Codeforces/Etrx.Loaders.Codeforces.Domain/Etrx.Loaders.Codeforces.Domain.csproj src/Etrx.Loaders/Etrx.Loaders.Codeforces/Etrx.Loaders.Codeforces.Domain/
COPY src/Etrx.Loaders/Etrx.Loaders.Codeforces/Etrx.Loaders.Codeforces.Infrastructure/Etrx.Loaders.Codeforces.Infrastructure.csproj src/Etrx.Loaders/Etrx.Loaders.Codeforces/Etrx.Loaders.Codeforces.Infrastructure/

RUN dotnet restore src/Etrx.Loaders/Etrx.Loaders.Codeforces/Etrx.Loaders.Codeforces.Api/Etrx.Loaders.Codeforces.Api.csproj

COPY src/Etrx.Core/Etrx.Core.Application/ src/Etrx.Core/Etrx.Core.Application/
COPY src/Etrx.Core/Etrx.Core.Domain/ src/Etrx.Core/Etrx.Core.Domain/
COPY src/Etrx.Core/Etrx.Core.Infrastructure/ src/Etrx.Core/Etrx.Core.Infrastructure/
COPY src/Etrx.Loaders/Etrx.Loaders.Codeforces/ src/Etrx.Loaders/Etrx.Loaders.Codeforces/
RUN dotnet publish src/Etrx.Loaders/Etrx.Loaders.Codeforces/Etrx.Loaders.Codeforces.Api/Etrx.Loaders.Codeforces.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

RUN apt-get update \
    && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*

EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Etrx.Loaders.Codeforces.Api.dll"]
