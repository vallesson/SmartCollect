#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Sotels.SmartCollect.CollectService/Sotels.SmartCollect.CollectService.csproj", "Sotels.SmartCollect.CollectService/"]
RUN dotnet restore "./Sotels.SmartCollect.CollectService/Sotels.SmartCollect.CollectService.csproj"
COPY . .
WORKDIR "/src/Sotels.SmartCollect.CollectService"
RUN dotnet build "./Sotels.SmartCollect.CollectService.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Sotels.SmartCollect.CollectService.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Sotels.SmartCollect.CollectService.dll"]