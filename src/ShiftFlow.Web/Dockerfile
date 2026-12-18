# Docker образ на ShiftFlow.
# Строи се от главната папка на хранилището (там е ShiftFlow.sln):
#   docker build -f src/ShiftFlow.Web/Dockerfile -t shiftflow .
#   docker run -p 8080:8080 -e ASPNETCORE_ENVIRONMENT=Development shiftflow
# После приложението е на http://localhost:8080

# 1) Компилиране и публикуване със .NET SDK
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Първо само проектните файлове, за да се кешира dotnet restore
COPY src/ShiftFlow.Data/ShiftFlow.Data.csproj src/ShiftFlow.Data/
COPY src/ShiftFlow.Services/ShiftFlow.Services.csproj src/ShiftFlow.Services/
COPY src/ShiftFlow.Web/ShiftFlow.Web.csproj src/ShiftFlow.Web/
RUN dotnet restore src/ShiftFlow.Web/ShiftFlow.Web.csproj

COPY src/ src/
RUN dotnet publish src/ShiftFlow.Web/ShiftFlow.Web.csproj -c Release -o /app/publish --no-restore

# 2) Малък образ само с runtime за изпълнение
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# SQLite базата се пази в /app/data (може да се закачи volume, за да не се губят данните)
RUN mkdir -p /app/data && chown -R app:app /app/data
ENV ConnectionStrings__DefaultConnection="Data Source=/app/data/shiftflow.db" \
    ASPNETCORE_HTTP_PORTS=8080
VOLUME /app/data

USER app
EXPOSE 8080
ENTRYPOINT ["dotnet", "ShiftFlow.Web.dll"]
