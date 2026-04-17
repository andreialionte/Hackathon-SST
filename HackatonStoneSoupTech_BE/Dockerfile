FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["HackatonStoneSoupTech_BE/HackatonStoneSoupTech_BE.csproj", "HackatonStoneSoupTech_BE/"]
RUN dotnet restore "HackatonStoneSoupTech_BE/HackatonStoneSoupTech_BE.csproj"
COPY . .
WORKDIR "/src/HackatonStoneSoupTech_BE"
RUN dotnet build "HackatonStoneSoupTech_BE.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "HackatonStoneSoupTech_BE.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "HackatonStoneSoupTech_BE.dll"]
