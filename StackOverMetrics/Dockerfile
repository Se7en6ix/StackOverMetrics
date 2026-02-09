#--- Base runtime stage ---
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:9090
EXPOSE 9090

# --- Build stage ---
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["StackOverMetrics/*.csproj", "StackOverMetrics/"]
COPY ["StackOverMetrics.Shared/*.csproj", "StackOverMetrics.Shared/"]
COPY ["StackOverMetrics.Domain/*.csproj", "StackOverMetrics.Domain/"]
COPY ["StackOverMetrics.Application/*.csproj", "StackOverMetrics.Application/"]
COPY ["StackOverMetrics.Infrastructure/*.csproj", "StackOverMetrics.Infrastructure/"]
RUN dotnet restore "./StackOverMetrics/StackOverMetrics.csproj"
COPY . .
WORKDIR "/src/StackOverMetrics"
RUN dotnet build "./StackOverMetrics.csproj" -c $BUILD_CONFIGURATION -o /app/build

# --- Publish stage ---
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./StackOverMetrics.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# --- Final runtime stage ---
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "StackOverMetrics.dll"]