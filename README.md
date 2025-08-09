# Payment API

A RESTful API for a payment system built with C# and .NET 8, designed to handle payment processing with high performance and reliability. The API supports creating, retrieving, and listing payments, and it is integrated with PostgreSQL for data storage, Redis for caching, and Docker for containerization.

## Main Features

-   **Create Payments**: Register new payments in the system.
-   **Retrieve Payments**: Get detailed information about a specific payment by its ID.
-   **List Payments**: View a paginated list of payments with support for filtering.
-   **Docker Support**: Run the entire application stack using Docker Compose.
-   **Swagger Documentation**: Interactive API documentation for easy testing and exploration.

## Technology Stack

-   **.NET 8**: The core framework for building the API.
-   **Entity Framework Core 8**: ORM for PostgreSQL database interaction.
-   **PostgreSQL**: Primary relational database for storing payment data.
-   **Redis**: In-memory data store for caching.
-   **MongoDB**: Used for logging and other non-relational data.
-   **Docker & Docker Compose**: For containerizing and running the application and its dependencies.
-   **Swagger (Swashbuckle)**: For API documentation and testing.
-   **xUnit**: For unit and integration testing.

## Installation Instructions

To run the API locally, follow these steps:

### 1. Clone the Repository

```bash
git clone git@github.com:TERAMED-SA/MS-Payment.git
cd MS-Payment
```

### 2. Set Up Environment Variables

Create a `.env` file in the root directory by copying the example file:

```bash
cp .env.exemple .env
```

Update the `.env` file with your local configuration, especially the database and Redis connection strings.

### 3. Restore Dependencies

```bash
dotnet restore
```

### 4. Apply Database Migrations

Ensure your PostgreSQL server is running, then apply the EF Core migrations to create the database schema:

```bash
dotnet ef database update --startup-project . --context PostgreSQLDbContext --output-dir src/Infra/Migrations
```
#### Or run new Migration
```powershell
dotnet ef migrations add InitialCreate --startup-project . --context PostgreSQLDbContext --output-dir src/Infra/Migrations
```

### 5. Start the API

```bash
dotnet run
```

The API will be available at `http://localhost:5000` (or the port specified in `launchSettings.json`).

## Configuration

The API is configured through environment variables, which are loaded from a `.env` file in development. The following variables are required:

| Variable                                    | Description                                               |
| ------------------------------------------- | --------------------------------------------------------- |
| `ConnectionStrings__DefaultConnection`      | PostgreSQL connection string.                             |
| `MongoDatabase__ConnectionString`           | MongoDB connection string.                                |
| `MongoDatabase__DatabaseName`               | MongoDB database name.                                    |
| `Redis__ConnectionString`                   | Redis connection string.                                  |
| `ApiKeySettings__Key`                       | API key for securing certain endpoints.                   |
| `Jwt__Secret`                               | JWT secret key for token validation.                      |

## Database Setup

Entity Framework Core is used for database migrations.

### Create a New Migration

To create a new migration after changing the data model, run:

```bash
dotnet ef migrations add <MigrationName> --startup-project . --context PostgreSQLDbContext --output-dir src/Infra/Migrations
```

### Apply Migrations

To apply existing migrations to the database, run:

```bash
dotnet ef database update --startup-project . --context PostgreSQLDbContext
```

## Running with Docker

The application can be fully started with Docker Compose, which will spin up the API container along with PostgreSQL, Redis, and MongoDB containers.

### Prerequisites

-   [Docker](https://www.docker.com/products/docker-desktop) installed.

### Start the Application

```bash
docker-compose up --build
```

## Contribution Guidelines

Contributions are welcome! To contribute to this project, please follow these steps:

1.  Fork the repository.
2.  Create a new branch (`git checkout -b feature/your-feature-name`).
3.  Make your changes and commit them (`git commit -m 'Add some feature'`).
4.  Push to the branch (`git push origin feature/your-feature-name`).
5.  Open a pull request.

## License

This project is licensed under the **MIT License**. See the [LICENSE](LICENSE) file for more details.
