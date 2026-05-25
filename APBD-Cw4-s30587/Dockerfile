FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["APBD-Cw4-s30587/APBD-Cw4-s30587.csproj", "APBD-Cw4-s30587/"]
RUN dotnet restore "APBD-Cw4-s30587/APBD-Cw4-s30587.csproj"
COPY . .
WORKDIR "/src/APBD-Cw4-s30587"
RUN dotnet build "./APBD-Cw4-s30587.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./APBD-Cw4-s30587.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "APBD-Cw4-s30587.dll"]
