FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src
COPY . .

RUN dotnet restore PLATAFORMAV3.Modern.slnx
RUN dotnet build PLATAFORMAV3.Modern.slnx --configuration Debug --no-restore
