#!/bin/sh

PROJECT=$1

if [ -z "$PROJECT" ]; then
  echo "Uso: ./add_packages.sh NombreProyecto"
  exit 1
fi

cd "$PROJECT" || exit 1

dotnet add package Ardalis.GuardClauses --version 5.0.0
dotnet add package Ardalis.Specification --version 9.3.1
dotnet add package Ardalis.Specification.EntityFrameworkCore --version 9.3.1
dotnet add package Dapper --version 2.1.66
dotnet add package DotNetEnv --version 3.1.1
dotnet add package MediatR --version 13.1.0
dotnet add package Microsoft.AspNetCore.OpenApi --version 10.0.0
dotnet add package Swashbuckle.AspNetCore --version 10.0.1
dotnet add package Carter --version 8.2.1

dotnet add package Microsoft.EntityFrameworkCore --version 8.0.24
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.24
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.24 --prerelease

dotnet add package Microsoft.CodeAnalysis.Common --version 4.7.0

dotnet restore
dotnet build