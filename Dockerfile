FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app
COPY src/Server/*.csproj ./
RUN dotnet restore
COPY src/Server/ ./
RUN dotnet build -c Release -o /app/build

FROM mcr.microsoft.com/dotnet/runtime:8.0
WORKDIR /app
COPY --from=build /app/build .
EXPOSE 1748 1749
ENTRYPOINT ["dotnet", "Server.dll"]

