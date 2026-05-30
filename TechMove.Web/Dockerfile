FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["TechMove.slnx", "./"]
COPY ["TechMove.Web/TechMove.Web.csproj", "TechMove.Web/"]
COPY ["TechMove.Core/TechMove.Core.csproj", "TechMove.Core/"]

RUN dotnet restore "TechMove.Web/TechMove.Web.csproj"

COPY . .
RUN dotnet publish "TechMove.Web/TechMove.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "TechMove.Web.dll"]