
# A Dockerfile is just a text file that contains instructions on how to build your application into a Docker image.
# How to install .NET

# How to copy your code

# How to build your app

# How to run it


# A Dockerfile is just a text file that contains instructions on how to build your application into a Docker image.

# Step 1: Build the app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy project files and restore dependencies
COPY *.sln ./
COPY *.csproj ./
RUN dotnet restore

# Copy everything else and build
COPY . ./
RUN dotnet publish -c Release -o /app/out

# Step 2: Use the runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/out .

ENTRYPOINT ["dotnet", "UserRoleManagementApi.dll"]
