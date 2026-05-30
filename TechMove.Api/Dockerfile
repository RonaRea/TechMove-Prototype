FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["TechMove.slnx", "./"]
COPY ["TechMove.Api/TechMove.Api.csproj", "TechMove.Api/"]
COPY ["TechMove.Core/TechMove.Core.csproj", "TechMove.Core/"]

RUN dotnet restore "TechMove.Api/TechMove.Api.csproj"

COPY . .
RUN dotnet publish "TechMove.Api/TechMove.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "TechMove.Api.dll"]