FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /app

COPY ["server.csproj", "./"]
RUN dotnet restore "server.csproj"

COPY . .
RUN dotnet publish "server.csproj" -c Release -o /out /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final

WORKDIR /app

COPY --from=build /out .

EXPOSE 5272

ENV ASPNETCORE_URLS="http://+:5272"
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT [ "dotnet", "server.dll" ]