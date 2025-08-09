FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ../ ./

RUN dotnet restore "Template.csproj"
RUN dotnet publish "Template.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:5034
EXPOSE 5034

ENTRYPOINT ["dotnet", "Template.dll"]
