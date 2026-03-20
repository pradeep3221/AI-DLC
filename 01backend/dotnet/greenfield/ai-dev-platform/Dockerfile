FROM mcr.microsoft.com/dotnet/sdk:8.0 AS builder
WORKDIR /src

# Copy project files
COPY ["src/Api/*.csproj", "src/Api/"]
COPY ["src/Application/*.csproj", "src/Application/"]
COPY ["src/Core/*.csproj", "src/Core/"]
COPY ["src/Infrastructure/*.csproj", "src/Infrastructure/"]

# Restore dependencies
RUN dotnet restore "src/Api/AiDevPlatform.Api.csproj"

# Copy source code
COPY . .
WORKDIR "/src/src/Api"

# Build
RUN dotnet build "AiDevPlatform.Api.csproj" -c Release -o /app/build

# Publish
FROM builder AS publish
RUN dotnet publish "AiDevPlatform.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=publish /app/publish .

# Expose ports
EXPOSE 5000 5001

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=40s --retries=3 \
    CMD ["dotnet", "exec", "AiDevPlatform.Api.dll", "health"]

# Run application
ENTRYPOINT ["dotnet", "AiDevPlatform.Api.dll"]
