FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY nuget.config Directory.Build.props Directory.Packages.props ./
COPY src/AiRag.Core/AiRag.Core.csproj src/AiRag.Core/
COPY src/AiRag.Azure/AiRag.Azure.csproj src/AiRag.Azure/
COPY src/AiRag.Mcp/AiRag.Mcp.csproj src/AiRag.Mcp/
COPY src/AiRag.Api/AiRag.Api.csproj src/AiRag.Api/
RUN dotnet restore src/AiRag.Api/AiRag.Api.csproj
COPY src/ src/
RUN dotnet publish src/AiRag.Api/AiRag.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
COPY data/sample data/sample
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "AiRag.Api.dll"]
