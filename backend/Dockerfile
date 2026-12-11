# ---------- Build stage: restores, compiles and publishes the API ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restore first, in its own layer, so packages are only downloaded again when the project file changes
COPY Franchises.Api/Franchises.Api.csproj Franchises.Api/
RUN dotnet restore Franchises.Api/Franchises.Api.csproj

COPY Franchises.Api/ Franchises.Api/
RUN dotnet publish Franchises.Api/Franchises.Api.csproj -c Release -o /app/publish --no-restore

# ---------- Runtime stage: only the ASP.NET Core runtime (no SDK, smaller image) ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Folder for the SQLite database (mounted as a volume), owned by the non-root user of the image
RUN mkdir -p /app/data && chown -R $APP_UID /app/data

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080 \
    ConnectionStrings__DefaultConnection="Data Source=/app/data/franchises.db"

USER $APP_UID
EXPOSE 8080

ENTRYPOINT ["dotnet", "Franchises.Api.dll"]
