FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY global.json Directory.Build.props Directory.Packages.props ./
COPY tools/github-workflow-mcp/GitHubWorkflowMcp.csproj tools/github-workflow-mcp/
RUN dotnet restore tools/github-workflow-mcp/GitHubWorkflowMcp.csproj

COPY tools/github-workflow-mcp/ tools/github-workflow-mcp/
RUN dotnet publish tools/github-workflow-mcp/GitHubWorkflowMcp.csproj --configuration Release --no-restore --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "AiGateway.GitHubWorkflowMcp.dll"]
