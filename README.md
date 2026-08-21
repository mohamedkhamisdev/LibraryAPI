<div align="center">

# 📚 LibraryAPI

*A modern RESTful Library Management API built with ASP.NET Core*

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-8.0-512BD4?logo=dotnet&logoColor=white)
![JWT](https://img.shields.io/badge/Auth-JWT-orange?logo=jsonwebtokens&logoColor=white)
![Swagger](https://img.shields.io/badge/Docs-Swagger-85EA2D?logo=swagger&logoColor=black)
![SQL Server](https://img.shields.io/badge/DB-SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![Platform](https://img.shields.io/badge/platform-windows%20%7C%20linux%20%7C%20macos-lightgrey)
![PRs Welcome](https://img.shields.io/badge/PRs-welcome-brightgreen.svg)

</div>

---

## ✨ Features

| Feature | Description |
|---------|-------------|
| 🔐 **Authentication** | Register & login with JWT token-based auth |
| 🛡️ **Password Security** | Passwords hashed with **BCrypt** |
| 📖 **Books** | Browse the catalog, view details, add books |
| 💳 **Subscriptions** | Users can subscribe and check their status |
| 🛒 **Purchases** | Buy books and view purchase history |
| 📊 **Reading Tracker** | Track reading progress & access control per book |
| 🧾 **Swagger UI** | Interactive API documentation out of the box |

---

## 🛠️ Tech Stack

| Layer | Technology |
|-------|-----------|
| Framework | ASP.NET Core Web API (.NET 8) |
| ORM | Entity Framework Core 8 |
| Database | SQL Server (LocalDB for dev) |
| Auth | JWT Bearer Authentication |
| Hashing | BCrypt.Net-Next |
| Docs | Swashbuckle (Swagger) |

---

## 🚀 Getting Started

### 📋 Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb) *(installed with Visual Studio)*

### ⚙️ Setup

1. **Clone the repository**

   ```bash
   git clone https://github.com/YOUR_USERNAME/LibraryAPI.git
   cd LibraryAPI
   ```

2. **Configure your JWT secret** 🔑

   > ℹ️ A **demo key** is included in `appsettings.json` so you can run the API
   > immediately for local testing. For anything real, replace it with your own
   > secret using [.NET User Secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets)
   > — it safely overrides the demo key on your machine and is never committed.

   ```bash
   cd LibraryAPI
   dotnet user-secrets init
   dotnet user-secrets set "Jwt:Key" "YOUR_SUPER_SECRET_KEY_MIN_32_CHARACTERS_LONG"
   ```

3. **Set up the database**

   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

4. **Run the API** ▶️

   ```bash
   dotnet run
   ```

5. **Explore it!** Open Swagger UI at:

   ```
   https://localhost:5267/swagger
   ```

---

## 🔌 API Endpoints

### 🔐 Auth
| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| `POST` | `/api/Auth/register` | Create a new account | ❌ |
| `POST` | `/api/Auth/login` | Login & receive JWT token | ❌ |

### 📖 Books
| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| `GET` | `/api/Book` | Get all books | ❌ |
| `GET` | `/api/Book/{id}` | Get book by id | ❌ |
| `POST` | `/api/Book` | Add a new book | ✅ |

### 💳 Subscription
| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| `POST` | `/api/Subscription/subscribe` | Subscribe a user | ✅ |
| `GET` | `/api/Subscription/my-status` | Get current subscription | ✅ |

### 🛒 Purchases
| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| `POST` | `/api/Purchase/{bookId}` | Purchase a book | ✅ |
| `GET` | `/api/Purchase/my-purchases` | My purchase history | ✅ |

### 📊 Reading
| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| `GET` | `/api/Reading/{bookId}/access` | Check reading access | ✅ |
| `POST` | `/api/Reading/{bookId}/progress` | Save reading progress | ✅ |

> 💡 Use the token from login as: `Authorization: Bearer <your-token>`

---

## 🗂️ Project Structure

```
LibraryAPI/
├── 📁 Controllers/     # API endpoints
│   ├── AuthController.cs
│   ├── BookController.cs
│   ├── PurchaseController.cs
│   ├── ReadingController.cs
│   └── SubscriptionController.cs
├── 📁 Data/            # EF Core DbContext
├── 📁 DTOs/            # Request/response models
├── 📁 Models/          # Domain entities
├── 📁 Properties/      # Launch settings
└── Program.cs          # App configuration & middleware
```

---

## 🔒 Security Notes

- 🔑 A demo JWT key ships in `appsettings.json` for quick local testing — override it with **User Secrets** for real use.
- 🧂 Passwords are hashed with BCrypt before storage.
- ✉️ Emails are unique-indexed at the database level.

---

<div align="center">

⭐ Found this useful? Give it a star!

</div>
