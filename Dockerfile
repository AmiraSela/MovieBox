FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["MovieBox.csproj", "./"]
RUN dotnet restore "./MovieBox.csproj"

COPY . .
RUN dotnet publish "./MovieBox.csproj" \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Production \
    ConnectionStrings__MovieBoxConnection="Data Source=/tmp/moviebox.db;Pooling=False"

COPY --from=build /app/publish .

EXPOSE 10000
USER $APP_UID
CMD ["sh", "-c", "dotnet MovieBox.dll --urls http://0.0.0.0:${PORT:-10000}"]
