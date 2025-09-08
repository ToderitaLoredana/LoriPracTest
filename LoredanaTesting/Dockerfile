# build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY . .
# Replace BlazorApp1 with your project name
RUN dotnet publish ./LoredanaTesting.csproj -c Release -o /app/publish

# runtime stage (static hosting)
FROM nginx:alpine
# SPA fallback: copy a minimal nginx.conf
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html
# nginx listens on 80
EXPOSE 80
