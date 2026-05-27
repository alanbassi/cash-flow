## Cash Flow

[![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-13-239120?logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![MongoDB](https://img.shields.io/badge/MongoDB-3.8-47A248?logo=mongodb&logoColor=white)](https://www.mongodb.com/)
[![Swagger](https://img.shields.io/badge/Swagger-10.1-85EA2D?logo=swagger&logoColor=111)](https://swagger.io/)
[![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?logo=docker&logoColor=white)](https://www.docker.com/)

## Solution Design
![](https://raw.githubusercontent.com/alanbassi/cash-flow/main/Architecture.drawio.png)

## Running the Application with Docker Compose
To run the application, Docker and Docker Compose must be installed on your machine.

From the project root folder, run:

```bash
docker compose up -d
```

## About the Project
### Frontend

The frontend is based on a [React project](https://github.com/luiizsilverio/dtmoney) licensed under MIT. Some changes were made to preserve the solution's ubiquitous language and to integrate it with the API.

### Backend

The backend was built from scratch and updated to .NET 10. It uses custom mapping, NetDevPack.SimpleMediator, Singleton, Swagger, Repository Pattern, MongoDB (NoSQL), CQRS, SOLID, Clean Code, and Clean Architecture practices.

## Changelog

See [CHANGELOG.md](CHANGELOG.md).

## Screenshots
![](https://raw.githubusercontent.com/alanbassi/cash-flow/main/frontend/public/screen1.png)
![](https://raw.githubusercontent.com/alanbassi/cash-flow/main/frontend/public/screen2.png)
