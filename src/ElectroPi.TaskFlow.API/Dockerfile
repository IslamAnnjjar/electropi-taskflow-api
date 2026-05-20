# syntax=docker/dockerfile:1.7

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["Directory.Build.props", "./"]
COPY ["global.json", "./"]
COPY ["src/ElectroPi.TaskFlow.Domain/ElectroPi.TaskFlow.Domain.csproj", "src/ElectroPi.TaskFlow.Domain/"]
COPY ["src/ElectroPi.TaskFlow.Application/ElectroPi.TaskFlow.Application.csproj", "src/ElectroPi.TaskFlow.Application/"]
COPY ["src/ElectroPi.TaskFlow.Infrastructure/ElectroPi.TaskFlow.Infrastructure.csproj", "src/ElectroPi.TaskFlow.Infrastructure/"]
COPY ["src/ElectroPi.TaskFlow.API/ElectroPi.TaskFlow.API.csproj", "src/ElectroPi.TaskFlow.API/"]
RUN dotnet restore "src/ElectroPi.TaskFlow.API/ElectroPi.TaskFlow.API.csproj"

COPY . .
WORKDIR /src/src/ElectroPi.TaskFlow.API
RUN dotnet publish "ElectroPi.TaskFlow.API.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_RUNNING_IN_CONTAINER=true

EXPOSE 8080
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "ElectroPi.TaskFlow.API.dll"]
