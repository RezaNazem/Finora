# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["Finora.sln", "./"]
COPY ["Finora.Rest/Finora.Rest.csproj", "Finora.Rest/"]
COPY ["Finora.Application/Finora.Application.csproj", "Finora.Application/"]
COPY ["Finora.Domain/Finora.Domain.csproj", "Finora.Domain/"]
COPY ["Infrastructure/Finora.DB/Finora.DB.csproj", "Infrastructure/Finora.DB/"]

RUN dotnet restore "Finora.sln"

COPY . .
WORKDIR /src/Finora.Rest
RUN dotnet publish "Finora.Rest.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Finora.Rest.dll"]
