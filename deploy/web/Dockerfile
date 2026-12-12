# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY global.json Directory.Build.props Directory.Packages.props AiGateway.sln ./
COPY src/ src/

RUN dotnet restore src/AiGateway.Admin/AiGateway.Admin.csproj
RUN dotnet publish src/AiGateway.Admin/AiGateway.Admin.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

FROM nginx:alpine AS runtime

COPY deploy/web/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/publish/wwwroot/ /usr/share/nginx/html/

EXPOSE 80

ENTRYPOINT ["nginx", "-g", "daemon off;"]
