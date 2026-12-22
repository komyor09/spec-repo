# Единый multi-stage Dockerfile для всех сервисов решения.
# Сервис выбирается аргументом PROJECT, например:
#   docker build --build-arg PROJECT=TravelAgency.Api -t travelagency-api .
ARG PROJECT=TravelAgency.Api

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG PROJECT
WORKDIR /src

# Сначала только файлы проектов — слой restore кешируется, пока не меняются зависимости.
COPY NuGet.Config TravelAgency.slnx ./
COPY src/TravelAgency.Domain/*.csproj src/TravelAgency.Domain/
COPY src/TravelAgency.Application/*.csproj src/TravelAgency.Application/
COPY src/TravelAgency.Infrastructure/*.csproj src/TravelAgency.Infrastructure/
COPY src/TravelAgency.Api/*.csproj src/TravelAgency.Api/
COPY src/TravelAgency.Web/*.csproj src/TravelAgency.Web/
COPY src/TravelAgency.Gateway/*.csproj src/TravelAgency.Gateway/
COPY src/TravelAgency.Notifications.Worker/*.csproj src/TravelAgency.Notifications.Worker/
RUN dotnet restore src/${PROJECT}/${PROJECT}.csproj

COPY src/ src/
RUN dotnet publish src/${PROJECT}/${PROJECT}.csproj -c Release -o /app --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
ARG PROJECT
ENV APP_DLL=${PROJECT}.dll \
    ASPNETCORE_HTTP_PORTS=8080
WORKDIR /app
COPY --from=build /app .
# Каталог для загруженных документов (монтируется томом в docker-compose).
RUN mkdir -p /app/App_Data && chown -R $APP_UID /app/App_Data
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["sh", "-c", "exec dotnet \"$APP_DLL\""]
