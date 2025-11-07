# syntax=docker/dockerfile:1-labs

################################################################################
# restore
################################################################################
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:9.0 AS restore
COPY *.sln* .
COPY --parents */*.csproj .
RUN --mount=type=cache,id=nuget,target=/root/.nuget/packages \
    dotnet restore

################################################################################
# build + tests
################################################################################
FROM restore AS build
ARG BUILD_CONFIGURATION
COPY . .
RUN --mount=type=cache,id=nuget,target=/root/.nuget/packages \
    dotnet build -c ${BUILD_CONFIGURATION} --no-restore --sc false
RUN dotnet test -c ${BUILD_CONFIGURATION} --no-restore --no-build\
    --logger "trx;LogFileName=test-results.trx"

################################################################################
# migrator-publish
################################################################################

################################################################################
# migrator-final
################################################################################

################################################################################
# api-publish
################################################################################
FROM build AS api-publish
ARG BUILD_CONFIGURATION
ARG SRC_DIR
RUN --mount=type=cache,id=nuget,target=/root/.nuget/packages \
    dotnet publish API -o ${SRC_DIR}/API -c ${BUILD_CONFIGURATION} \
    --no-restore --no-build -p:UseAppHost=false

################################################################################
# api-final
################################################################################
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS api-final
USER $APP_UID
ARG SRC_DIR
WORKDIR ${SRC_DIR}
COPY --from=api-publish --chown=${APP_UID}:${APP_UID} ${SRC_DIR}/API ./
ENTRYPOINT ["dotnet", "API.dll"]

################################################################################
# api-dev
################################################################################
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS api-dev
ENTRYPOINT ["dotnet", "watch", "--project", "API", "--no-launch-profile"]