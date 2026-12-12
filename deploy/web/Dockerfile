# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY global.json Directory.Build.props Directory.Packages.props AiGateway.sln ./
COPY src/ src/

RUN dotnet restore AiGateway.sln
RUN dotnet publish src/AiGateway.Admin/AiGateway.Admin.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

FROM nginx:alpine AS runtime

COPY deploy/web/nginx.conf /etc/nginx/conf.d/default.conf
COPY deploy/web/enable-development-auth.sh /docker-entrypoint.d/40-enable-development-auth.sh
RUN chmod +x /docker-entrypoint.d/40-enable-development-auth.sh \
    && nginx -t \
    && sh -n /docker-entrypoint.d/40-enable-development-auth.sh
COPY --from=build /app/publish/wwwroot/ /usr/share/nginx/html/

EXPOSE 80

ENTRYPOINT ["nginx", "-g", "daemon off;"]
