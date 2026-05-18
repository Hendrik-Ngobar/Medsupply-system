FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY Medsupply-system.sln ./
COPY src/MedsupplySystem.Domain/MedsupplySystem.Domain.csproj src/MedsupplySystem.Domain/
COPY src/MedsupplySystem.Application/MedsupplySystem.Application.csproj src/MedsupplySystem.Application/
COPY src/MedsupplySystem.Infrastructure/MedsupplySystem.Infrastructure.csproj src/MedsupplySystem.Infrastructure/
COPY src/MedsupplySystem.Web/MedsupplySystem.Web.csproj src/MedsupplySystem.Web/
COPY tests/MedsupplySystem.Tests/MedsupplySystem.Tests.csproj tests/MedsupplySystem.Tests/

RUN dotnet restore Medsupply-system.sln

COPY . .
RUN dotnet publish src/MedsupplySystem.Web/MedsupplySystem.Web.csproj \
    --configuration Release \
    --output /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

RUN mkdir -p /app/wwwroot/uploads/users

EXPOSE 8080
ENTRYPOINT ["sh", "-c", "dotnet MedsupplySystem.Web.dll --urls http://0.0.0.0:${PORT:-8080}"]
