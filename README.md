# WeBS — Inventory Management System

A full-stack, multi-company Inventory Management System built using **ASP.NET Core 10, React, Entity Framework Core and SQL Server**.

The application allows companies to manage products, categories and inventory through a web-based interface with authentication and company-specific data isolation.

**Developer:** Ritik Trivedi

**GitHub:** https://github.com/ritik4400/inventory-management-system

---

## Features

- **Authentication:** User registration and login using JWT authentication.
- **Multi-company support:** Company-based data isolation.
- **Product management:** Create, view, update and delete products.
- **Category management:** Organize products into categories.
- **Inventory tracking:** Manage product information and inventory.
- **Product search:** Search and find products.
- **Pricing management:** MRP, selling price and automatic discount calculation.
- **Product images:** Support for product image URLs.
- **Public catalog:** Company-specific product catalog.
- **API documentation:** Swagger / OpenAPI.
- **Responsive UI:** React-based interface with light and dark themes.

## Technology Stack

| Layer | Technologies |
|---|---|
| Backend | C#, ASP.NET Core 10, Web API |
| ORM | Entity Framework Core |
| Database | Microsoft SQL Server |
| Authentication | JWT |
| Frontend | React, Vite, JavaScript |
| API communication | Axios |
| Routing | React Router |
| Icons | Lucide React |
| API testing | Postman |
| Development tools | Visual Studio Code, SSMS, Git |

## Architecture

```text
                React Frontend
                     |
                     | HTTP Requests
                     |
              ASP.NET Core API
                     |
              Authentication
                 (JWT)
                     |
             Company Data Isolation
                     |
             Entity Framework Core
                     |
                SQL Server
```

The frontend communicates with the ASP.NET Core Web API through HTTP requests.

The backend handles business logic, authentication, validation and database operations.

Each authenticated company user is associated with a `CompanyId`. Protected operations use the authenticated user's company context to scope data.

## Project Structure

```text
inventory-management-system/
│
├── Inventory.API/
│   ├── Controllers/
│   ├── Data/
│   ├── Models/
│   ├── DTOs/
│   ├── Services/
│   ├── Migrations/
│   ├── Properties/
│   ├── appsettings.json
│   └── Program.cs
│
├── frontend/
│   ├── src/
│   ├── public/
│   ├── package.json
│   └── vite.config.js
│
├── docs/
├── InventoryManagement.slnx
├── InventoryManagement.postman_collection.json
├── .gitignore
└── README.md
```

*The exact folders may vary depending on the current source structure.*

---

# Getting Started

Follow these steps to run the project locally.

## 1. Prerequisites

Install the following tools:

| Tool | Required version |
|---|---|
| .NET SDK | 10.0 |
| Node.js | 24.x or compatible |
| npm | Included with Node.js |
| SQL Server LocalDB | Installed |
| SQL Server Management Studio | Optional |
| Git | Latest stable version |

Verify installations:

```powershell
dotnet --version
node --version
npm --version
git --version
```

## 2. Clone the Repository

Open PowerShell or the VS Code terminal:

```powershell
git clone https://github.com/ritik4400/inventory-management-system.git
```

Navigate into the project:

```powershell
cd inventory-management-system
```

## 3. Configure SQL Server

This project can run locally using SQL Server LocalDB.

The database server used during local development is:

```text
(localdb)\MSSQLLocalDB
```

The application uses the database:

```text
InventoryManagementDb
```

Configure the connection string through .NET User Secrets.

Run:

```powershell
dotnet user-secrets init --project .\Inventory.API\Inventory.API.csproj
```

Set the database connection:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=InventoryManagementDb;Trusted_Connection=True;TrustServerCertificate=True;" --project .\Inventory.API\Inventory.API.csproj
```

Set a private JWT signing key:

```powershell
dotnet user-secrets set "Jwt:Key" "REPLACE_WITH_YOUR_OWN_LONG_RANDOM_SECRET_KEY" --project .\Inventory.API\Inventory.API.csproj
```

Replace the placeholder with your own long, random secret.

Other JWT settings can remain in `appsettings.json`:

```json
"Jwt": {
  "Issuer": "Inventory.API",
  "Audience": "Inventory.Client",
  "ExpiresInMinutes": 60
}
```

**Important:** Never commit passwords, JWT signing keys or production database credentials to GitHub.

## 4. Run the Backend

Open a terminal in the project root:

```powershell
cd inventory-management-system
```

Restore backend dependencies:

```powershell
dotnet restore .\Inventory.API\Inventory.API.csproj
```

Apply Entity Framework Core migrations:

```powershell
dotnet ef database update --project .\Inventory.API\Inventory.API.csproj --startup-project .\Inventory.API\Inventory.API.csproj
```

Start the backend:

```powershell
dotnet run --project .\Inventory.API\Inventory.API.csproj --launch-profile http
```

The API should start at:

```text
http://localhost:5228
```

### Swagger Documentation

Open the following URL in your browser:

http://localhost:5228/swagger

Swagger provides an interface to explore and test available API endpoints.

**Keep the backend terminal running while using the frontend.**

## 5. Run the Frontend

Open a second terminal in VS Code.

Navigate to the frontend directory:

```powershell
cd inventory-management-system\frontend
```

Install frontend dependencies:

```powershell
npm install
```

Start the React development server:

```powershell
npm run dev
```

Vite will display the local frontend URL in the terminal. By default, it is:

```text
http://localhost:5173
```

Open the displayed URL in your browser.

**Keep both backend and frontend terminals running.**

---

# API Endpoints

The following are the main API routes exposed by the application.

### Authentication

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/auth/signup` | Register a company account |
| POST | `/api/auth/login` | Authenticate a user |

### Products

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/products` | Retrieve products |
| POST | `/api/products` | Create a product |
| PUT | `/api/products/{id}` | Update a product |
| DELETE | `/api/products/{id}` | Delete a product |

### Categories

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/categories` | Retrieve categories |
| POST | `/api/categories` | Create a category |
| PUT | `/api/categories/{id}` | Update a category |
| DELETE | `/api/categories/{id}` | Delete a category |

### Public Catalog

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/catalog/{companyId}/products` | Retrieve a company's public products |
| GET | `/api/catalog/{companyId}/products/{id}` | Retrieve a public product |

Refer to Swagger for the complete API documentation and request/response details.

---

# Database Migrations

Entity Framework Core migrations are used to manage database schema changes.

To create a new migration:

```powershell
dotnet ef migrations add MigrationName --project .\Inventory.API\Inventory.API.csproj --startup-project .\Inventory.API\Inventory.API.csproj
```

To apply migrations:

```powershell
dotnet ef database update --project .\Inventory.API\Inventory.API.csproj --startup-project .\Inventory.API\Inventory.API.csproj
```

To view available migrations:

```powershell
dotnet ef migrations list --project .\Inventory.API\Inventory.API.csproj --startup-project .\Inventory.API\Inventory.API.csproj
```

---

# Testing

The project includes a Postman collection for API testing:

```text
InventoryManagement.postman_collection.json
```

Import the collection into Postman and configure the appropriate local API URL and authentication token.

Test the main workflows:

1. Register a company account.
2. Log in and obtain an authentication token.
3. Create and manage product categories.
4. Create, update and delete products.
5. Test authenticated API requests.
6. Verify company-specific data isolation.
7. Browse the public company catalog.

---

# Running the Complete Application

You need two separate terminals.

**Terminal 1 — Backend**

```powershell
cd inventory-management-system

dotnet run --project .\Inventory.API\Inventory.API.csproj --launch-profile http
```

**Terminal 2 — Frontend**

```powershell
cd inventory-management-system\frontend

npm install
npm run dev
```

| Application | Local URL |
|---|---|
| React Frontend | http://localhost:5173 |
| ASP.NET Core API | http://localhost:5228 |
| Swagger | http://localhost:5228/swagger |
| SQL Server | `(localdb)\MSSQLLocalDB` |

---

# Future Improvements

- Stock movement history.
- Low-stock notifications.
- Purchase and sales management.
- Dashboard with inventory analytics.
- Role-based authorization.
- Automated backend and frontend tests.
- Cloud deployment.

---

## Developer

**Ritik Trivedi**

Software Developer | C# | ASP.NET Core | React | SQL Server | Entity Framework Core

GitHub: https://github.com/ritik4400

*This repository is an adapted and extended version of the original Inventory Management project. Original source: https://github.com/Prapti1103/Inventory-Management. Retain applicable author attribution and comply with the original project's license and reuse permissions.*
