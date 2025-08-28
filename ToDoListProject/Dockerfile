# Base runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and projects
COPY ../ToDoListProject.sln ./
COPY ../ToDoListProject/ ./ToDoListProject/
COPY ../ToDoListProject.Tests/ ./ToDoListProject.Tests/
COPY ../ToDoListProject.IntegrationTests/ ./ToDoListProject.IntegrationTests/

# Restore dependencies
RUN dotnet restore ToDoListProject/ToDoListProject.csproj

# Build and publish app to /app/publish
RUN dotnet publish ToDoListProject/ToDoListProject.csproj -c Release -o /app/publish

# Final image
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "ToDoListProject.dll"]
