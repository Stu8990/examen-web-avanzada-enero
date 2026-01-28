FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS base
WORKDIR /app
EXPOSE 8085

FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src
COPY ["APIEmpresa.csproj", "."]
RUN dotnet restore "APIEmpresa.csproj"
COPY . .
RUN dotnet build "APIEmpresa.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "APIEmpresa.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_URLS=http://+:8085
ENV ASPNETCORE_ENVIRONMENT=Production
ENTRYPOINT ["dotnet", "APIEmpresa.dll"]
