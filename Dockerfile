
FROM mcr.microsoft.com/dotnet/sdk:10:0 AS build
WORKDIR /app
COPY . .

WORKDIR /app/src/EduFlowHub.Api
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "EduFlowHub.Api.dll"]
