# --- Сборка ---
# ВНИМАНИЕ: было "sdk:10:0" (двоеточие вместо точки) — образ не находился.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Сначала только .csproj — чтобы restore кэшировался отдельно от кода.
# При изменении исходников restore не повторяется.
COPY *.slnx ./
COPY src/EduFlowHub.Api/EduFlowHub.Api.csproj src/EduFlowHub.Api/
COPY src/EduFlowHub.Application/EduFlowHub.Application.csproj src/EduFlowHub.Application/
COPY src/EduFlowHub.Domain/EduFlowHub.Domain.csproj src/EduFlowHub.Domain/
COPY src/EduFlowHub.Infrastracture/EduFlowHub.Infrastracture.csproj src/EduFlowHub.Infrastracture/
RUN dotnet restore src/EduFlowHub.Api/EduFlowHub.Api.csproj

COPY . .
RUN dotnet publish src/EduFlowHub.Api/EduFlowHub.Api.csproj \
    -c Release -o /app/publish /p:UseAppHost=false

# --- Запуск ---
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
COPY --from=build /app/publish .

# Точка монтирования тома. Создаём заранее и отдаём права
# непривилегированному пользователю: иначе запись упадёт с EACCES,
# потому что том монтируется от root, а процесс работает под APP_UID.
RUN mkdir -p /app/storage && chown -R $APP_UID /app/storage
USER $APP_UID
VOLUME /app/storage

EXPOSE 8080
ENTRYPOINT ["dotnet", "EduFlowHub.Api.dll"]
