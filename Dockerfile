FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Install PostgreSQL EF Core tools
RUN dotnet tool install --global dotnet-ef
ENV PATH="${PATH}:/root/.dotnet/tools"

# Copier le fichier projet et restaurer les dépendances
COPY ["Eventhandler.csproj", "."]
RUN dotnet restore "Eventhandler.csproj"

# Copier tout le reste et compiler
COPY . .
RUN dotnet publish "Eventhandler.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
EXPOSE 5138
ENV ASPNETCORE_URLS=http://+:5138
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Eventhandler.dll"]