# Base image for running
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5007
EXPOSE 7069
ENV ASPNETCORE_URLS="https://+:7069;http://+:5007"

# Build image
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["ToDoDiligent/ToDoDiligent.csproj", "ToDoDiligent/"]
RUN dotnet restore "ToDoDiligent/ToDoDiligent.csproj"
COPY . .
WORKDIR "/src/ToDoDiligent"
RUN dotnet build "ToDoDiligent.csproj" -c Release -o /app/build

# Publish
FROM build AS publish
RUN dotnet publish "ToDoDiligent.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final stage
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ToDoDiligent.dll"]
