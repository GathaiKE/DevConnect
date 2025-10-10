FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /app

COPY ["DevConnect.Api.csproj", "./"]
RUN dotnet restore "DevConnect.Api.csproj"

COPY . .
RUN dotnet publish "DevConnect.Api.csproj" -c Release -o /out /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final

WORKDIR /app

COPY --from=build /out .

EXPOSE 5272

ENV ASPNETCORE_URLS="http://+:5272"
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT [ "dotnet", "DevConnect.Api.dll" ]