# build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish LoredanaTesting.Api.csproj -c Release -o /out

# run
FROM mcr.microsoft.com/dotnet/aspnet:9.0-alpine
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:5199
EXPOSE 5199
COPY --from=build /out .
ENTRYPOINT ["dotnet","LoredanaTesting.Api.dll"]
