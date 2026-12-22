FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /build
COPY ["KarataClub.Api/KarataClub.Api.csproj","KarataClub.Api/"]
COPY ["KarataClub.Application/KarataClub.Application.csproj","KarataClub.Application/"]
COPY ["KarataClub.Domain/KarataClub.Domain.csproj","KarataClub.Domain/"]
COPY ["KarataClub.Infrastructure/KarataClub.Infrastructure.csproj","KarataClub.Infrastructure/"]
COPY ["Directory.Build.props","."]
COPY ["Directory.Packages.props","."]
RUN dotnet restore "KarataClub.Api/KarataClub.Api.csproj"
COPY . . 
RUN dotnet publish "KarataClub.Api/KarataClub.Api.csproj" -c release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app ./
ENTRYPOINT ["dotnet","KarataClub.Api.dll"]


