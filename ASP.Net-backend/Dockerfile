FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore SchoolManagement.Api/SchoolManagement.Api.csproj
# Generate the missing EF migration in the build stage until the verified migration is committed.
RUN dotnet tool install --tool-path /tools dotnet-ef --version 10.0.1
RUN ConnectionStrings__DefaultConnection='Server=localhost;Database=lyra;User=design;Password=design-only' JwtSettings__Secret='design-time-only-not-a-runtime-secret-1234' /tools/dotnet-ef migrations add AcademicModules --project SchoolManagement.Infrastructure --startup-project SchoolManagement.Api --context Context
RUN dotnet publish SchoolManagement.Api/SchoolManagement.Api.csproj -c Release -o /app --no-restore
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8080
USER app
EXPOSE 8080
ENTRYPOINT ["dotnet","SchoolManagement.Api.dll"]
