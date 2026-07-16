FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["src/sigps-backend.Api/sigps-backend.Api.csproj", "src/sigps-backend.Api/"]
COPY ["src/sigps-backend.Application/sigps-backend.Application.csproj", "src/sigps-backend.Application/"]
COPY ["src/sigps-backend.Infrastructure/sigps-backend.Infrastructure.csproj", "src/sigps-backend.Infrastructure/"]
COPY ["src/sigps-backend.Domain/sigps-backend.Domain.csproj", "src/sigps-backend.Domain/"]

RUN dotnet restore "src/sigps-backend.Api/sigps-backend.Api.csproj"

COPY . .

WORKDIR /src/src/sigps-backend.Api
RUN dotnet build "sigps-backend.Api.csproj" -c Release -o /app/build --no-restore

FROM build AS publish
RUN dotnet publish "sigps-backend.Api.csproj" -c Release -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

RUN adduser --disabled-password --home /app --gecos '' appuser \
    && chown -R appuser /app
USER appuser

COPY --from=publish --chown=appuser /app/publish .

RUN mkdir -p /app/logs

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "sigps-backend.Api.dll"]