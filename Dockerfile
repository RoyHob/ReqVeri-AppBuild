# Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ReqVeri.slnx ./
COPY src/ReqVeri.Domain/ReqVeri.Domain.csproj src/ReqVeri.Domain/
COPY src/ReqVeri.Application/ReqVeri.Application.csproj src/ReqVeri.Application/
COPY src/ReqVeri.Infrastructure/ReqVeri.Infrastructure.csproj src/ReqVeri.Infrastructure/
COPY src/ReqVeri.Web/ReqVeri.Web.csproj src/ReqVeri.Web/
RUN dotnet restore src/ReqVeri.Web/ReqVeri.Web.csproj
COPY src/ src/
RUN dotnet publish src/ReqVeri.Web/ReqVeri.Web.csproj -c Release -o /app --no-restore

# Run
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "ReqVeri.Web.dll"]
