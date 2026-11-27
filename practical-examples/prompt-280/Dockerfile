FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish Example.csproj -c Release -o /app/publish
FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
RUN mkdir -p /app/data && chown app:app /app/data
VOLUME ["/app/data"]
USER $APP_UID
ENTRYPOINT ["dotnet","Example.dll"]
