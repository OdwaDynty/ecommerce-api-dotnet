# E-Commerce API (.NET)

A secure backend API for an e-commerce system built using ASP.NET Core.

## 🚀 Features

- JWT Authentication (Login/Register)
- Role-Based Access Control (Admin/User)
- Product Management (CRUD)
- Order Management (Create + View Orders)
- Entity Framework Core (SQL Server)
- Swagger API Documentation

---

## 🔐 Authentication

Users can:

- Register
- Login → Receive JWT Token
- Use token to access protected endpoints

Roles:
- User → View products, create orders
- Admin → Full access (create, update, delete)

---

## 📦 API Endpoints

### Auth
- POST `/api/auth/register`
- POST `/api/auth/login`

### Products
- GET `/api/products`
- POST `/api/products` (Admin)
- PUT `/api/products/{id}` (Admin)
- DELETE `/api/products/{id}` (Admin)

### Orders
- POST `/api/orders`
- GET `/api/orders/my-orders`
- GET `/api/orders` (Admin)

---

## 🛠️ Tech Stack

- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT Authentication
- Swagger (Swashbuckle)

---

## ⚙️ Setup Instructions

1. Clone the repo
git clone https://github.com/OdwaDynty/ecommerce-api-dotnet.git


2. Open in Visual Studio

3. Configure your database in:

appsettings.Development.json


4. Run migrations
dotnet ef database update


5. Run the project

dotnet run


6. Open Swagger

https://localhost:xxxx/swagger

## 📌 Notes

- Passwords are hashed before storage
- JWT is used for secure authentication
- Sensitive config is excluded from GitHub

---

## 👨‍💻 Author

Odwa