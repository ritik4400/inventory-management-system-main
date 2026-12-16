````markdown
# WeBS by Ritik Trivedi — Inventory Management System

A full-stack **multi-company Inventory Management System** built with **ASP.NET Core 10, React, SQL Server and EF Core**.

🔗 **GitHub:** https://github.com/ritik4400/inventory-management-system.git

### ✨ Key Features
- 🔐 JWT Authentication & secure password hashing
- 🏢 Multi-company / tenant-based data isolation
- 📦 Product & Category CRUD
- 🔎 Product search and inventory tracking
- 💰 MRP, Selling Price & automatic discount calculation
- 🖼️ Product image support
- 🌐 Public company-specific product catalog
- ✅ Validation & structured API error handling
- 📖 Swagger / OpenAPI
- 🧪 Postman API collection
- 📱 Responsive React UI with Light/Dark mode

### 🛠️ Tech Stack
**Backend:** ASP.NET Core 10 • C# • EF Core • SQL Server • JWT  
**Frontend:** React • Vite • Axios • React Router • Lucide React  
**Tools:** Swagger • Postman • Git • GitHub • SSMS

### 🏗️ Architecture
```text
React
  ↓
ASP.NET Core Web API
  ↓
JWT + Company Isolation
  ↓
Entity Framework Core
  ↓
SQL Server
````

Each admin belongs to a company, and protected APIs automatically scope products and categories to the authenticated company's `CompanyId`.

### 🔌 API Highlights

```text
POST   /api/auth/signup
POST   /api/auth/login

GET    /api/products
POST   /api/products
PUT    /api/products/{id}
DELETE /api/products/{id}

GET    /api/categories
POST   /api/categories
PUT    /api/categories/{id}
DELETE /api/categories/{id}

GET    /api/catalog/{companyId}/products
GET    /api/catalog/{companyId}/products/{id}
```

### ▶️ Run Locally

**Backend**

```powershell
dotnet ef database update --project Inventory.API/Inventory.API.csproj --startup-project Inventory.API/Inventory.API.csproj
dotnet run --project Inventory.API --launch-profile http
```

**Frontend**

```powershell
cd frontend
npm install
npm run dev
```

**Swagger:** `http://localhost:5228/swagger`

### 🧪 Testing

Postman collection: `InventoryManagement.postman_collection.json`

Validated:
`200 OK` • `201 Created` • `400 Bad Request` • `401 Unauthorized` • `404 Not Found` • `409 Conflict`

### 📁 Project Structure

```text
Inventory-Management/
├── Inventory.API/                         # ASP.NET Core API
├── frontend/                              # React application
├── docs/                                  # Documentation & screenshots
├── InventoryManagement.postman_collection.json
├── InventoryManagement.slnx
└── README.md
```

### 👩‍💻 Developer

**Ritik Trivedi**
ASP.NET Core • C# • React • SQL Server • EF Core

```
```
