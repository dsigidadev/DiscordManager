#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["src/HackerSpace.ServerManager.Web/HackerSpace.ServerManager.Web.csproj", "src/HackerSpace.ServerManager.Web/"]
COPY ["src/HackerSpace.ServerManager.Core/HackerSpace.ServerManager.Core.csproj", "src/HackerSpace.ServerManager.Core/"]
COPY ["src/HackerSpace.ServerManager.Domain/HackerSpace.ServerManager.Domain.csproj", "src/HackerSpace.ServerManager.Domain/"]
COPY ["src/HackerSpace.ServerManager.Infrastructure/HackerSpace.ServerManager.Infrastructure.csproj", "src/HackerSpace.ServerManager.Infrastructure/"]
RUN dotnet restore "src/HackerSpace.ServerManager.Web/HackerSpace.ServerManager.Web.csproj"
COPY . .
WORKDIR "/src/src/HackerSpace.ServerManager.Web"
RUN dotnet build "HackerSpace.ServerManager.Web.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "HackerSpace.ServerManager.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "HackerSpace.ServerManager.Web.dll"]