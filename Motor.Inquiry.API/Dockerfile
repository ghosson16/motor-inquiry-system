# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Motor.Inquiry.API/Motor.Inquiry.API.csproj", "Motor.Inquiry.API/"]
COPY ["Motor.Inquiry.Application/Motor.Inquiry.Application.csproj", "Motor.Inquiry.Application/"]
COPY ["Motor.Inquiry.Domain/Motor.Inquiry.Domain.csproj", "Motor.Inquiry.Domain/"]
COPY ["Motor.Inquiry.Infrastructure/Motor.Inquiry.Infrastructure.csproj", "Motor.Inquiry.Infrastructure/"]
RUN dotnet restore "./Motor.Inquiry.API/Motor.Inquiry.API.csproj"
COPY . .
WORKDIR "/src/Motor.Inquiry.API"
RUN dotnet build "./Motor.Inquiry.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Motor.Inquiry.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Motor.Inquiry.API.dll"]