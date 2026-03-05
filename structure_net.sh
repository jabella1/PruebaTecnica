#!/bin/sh

PROJECT_NAME=$1

if [ -z "$PROJECT_NAME" ]; then
  echo "Uso: ./structure_net.sh NombreProyecto"
  exit 1
fi

if [ ! -f "$PROJECT_NAME/$PROJECT_NAME.csproj" ]; then
  echo "No se encontro $PROJECT_NAME/$PROJECT_NAME.csproj"
  exit 1
fi

BASE_PATH="$PROJECT_NAME"

mkdir -p "$BASE_PATH/Application/Features/Example/Endpoints"
mkdir -p "$BASE_PATH/Application/Features/Example/V1/Commands/DTOs"
mkdir -p "$BASE_PATH/Application/Features/Example/V1/Commands/Handlers"
mkdir -p "$BASE_PATH/Application/Features/Example/V1/Queries/DTOs"
mkdir -p "$BASE_PATH/Application/Features/Example/V1/Queries/Handlers"

mkdir -p "$BASE_PATH/Domain/Entities"
mkdir -p "$BASE_PATH/Domain/Options"
mkdir -p "$BASE_PATH/Domain/Wrappers"

mkdir -p "$BASE_PATH/Infrastructure/Repositories/Contracts"
mkdir -p "$BASE_PATH/Infrastructure/Repositories/RepositoryInjection"


touch "$BASE_PATH/Application/Features/Example/Endpoints/ExampleEndpoint.cs"
touch "$BASE_PATH/Application/Features/Example/V1/Commands/CreateExampleCommand.cs"
touch "$BASE_PATH/Application/Features/Example/V1/Commands/Handlers/CreateExampleCommandHandler.cs"
touch "$BASE_PATH/Application/Features/Example/V1/Queries/GetExampleQuery.cs"
touch "$BASE_PATH/Application/Features/Example/V1/Queries/Handlers/GetExampleQueryHandler.cs"

touch "$BASE_PATH/Domain/Entities/ExampleEntity.cs"
touch "$BASE_PATH/Infrastructure/Repositories/Contracts/IExampleRepository.cs"
touch "$BASE_PATH/Infrastructure/Repositories/ExampleRepository.cs"

echo "Estructura creada en $PROJECT_NAME"