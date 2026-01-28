FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS base
WORKDIR /app
EXPOSE 8087

FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src
COPY ["APICliente.csproj", "."]
RUN dotnet restore "APICliente.csproj"
COPY . .
RUN dotnet build "APICliente.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "APICliente.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_URLS=http://+:8087
ENV ASPNETCORE_ENVIRONMENT=Production
ENTRYPOINT ["dotnet", "APICliente.dll"]
