#Server Manager

![.NET](https://img.shields.io/badge/.NET-7-blueviolet)
![Build Status](https://img.shields.io/badge/build-passing-brightgreen)
![License](https://img.shields.io/badge/license-MIT-green)


Server Manager is a modular backend system for managing accounts, bots, inventory, items, server roles, statistics, store, users, and wallets for a community platform. The project is structured as a multi-layered .NET solution with clear separation of concerns and extensibility in mind.

## Architecture Overview
- **src/HackerSpace.ServerManager.Core**: Core business logic, features, domain services, and common interfaces.
- **src/HackerSpace.ServerManager.Domain**: Domain entities, value objects, enums, and domain-specific interfaces.
- **src/HackerSpace.ServerManager.Infrastructure**: Data access (EF Core), repository implementations, and database context.
- **src/HackerSpace.ServerManager.Web**: ASP.NET Core Web API, controllers, SignalR, and web-specific services.
- **nginx/**: Nginx configuration and Dockerfile for reverse proxy setup.
- **env/**: Environment variables and production startup scripts.
- **tests/**: Unit and integration tests for core, domain, and web layers.

## Getting Started

### Prerequisites
- .NET 7 SDK
- Docker & Docker Compose
- PostgreSQL (or use Dockerized DB)

### Build & Run (Development)
1. Restore dependencies:
	```sh
	dotnet restore
	```
2. Build the solution:
	```sh
	dotnet build
	```
3. Run the web project:
	```sh
	dotnet run --project src/HackerSpace.ServerManager.Web
	```

### Production (Docker)
1. Copy and edit `env/.env` as needed.
2. Start all services:
	```sh
	docker-compose up --build
	```

### Testing
- Run all tests:
  ```sh
  dotnet test
  ```
- Integration tests: see `tests/HackerSpace.ServerManager.IntegrationTesting/`
- Unit tests: see `tests/HackerSpace.ServerManager.UnitTesting/`

## Key Conventions
- Features are organized by domain in `src/HackerSpace.ServerManager.Core/Features/`.
- Domain-driven design: entities and value objects in `Domain/`, business logic in `Core/`.
- Exception handling: custom exceptions in `Core/Exceptions` and `Domain/Exceptions`.
- Dependency injection is configured via `Dependencies.cs` in each layer.
- Database migrations managed via EF Core in `Infrastructure/Migrations`.

## Configuration
- App settings: `src/HackerSpace.ServerManager.Web/appsettings.json`
- Nginx: `nginx/nginx.conf`
- Environment: `env/.env`

## 📄 License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.
