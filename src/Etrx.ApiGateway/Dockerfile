FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/Etrx.ApiGateway/Etrx.ApiGateway.csproj src/Etrx.ApiGateway/
RUN dotnet restore src/Etrx.ApiGateway/Etrx.ApiGateway.csproj

COPY src/Etrx.ApiGateway/ src/Etrx.ApiGateway/
RUN dotnet publish src/Etrx.ApiGateway/Etrx.ApiGateway.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Etrx.ApiGateway.dll"]
