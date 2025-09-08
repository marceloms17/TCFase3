#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["games/src/Games.Api/Games.Api.csproj", "games/src/Games.Api/"]
COPY ["games/src/Games.Application/Games.Application.csproj", "games/src/Games.Application/"]
COPY ["games/src/Games.Domain/Games.Domain.csproj", "games/src/Games.Domain/"]
COPY ["games/src/Games.Infrastructure/Games.Infrastructure.csproj", "games/src/Games.Infrastructure/"]
RUN dotnet restore "./games/src/Games.Api/Games.Api.csproj"
COPY . .
WORKDIR "/src/games/src/Games.Api"
RUN dotnet build "./Games.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Games.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Games.Api.dll"]
