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
