# ArticleApp Web API

A clean, modular, and secure RESTful Web API built with ASP.NET Core 8, designed for managing articles, comments, and user profiles.

## 🚀 Features

- **User Authentication & Authorization**: Secure identity management using ASP.NET Core Identity and JWT (JSON Web Tokens).
- **Article Management**: Full CRUD (Create, Read, Update, Delete) operations for articles.
- **Commenting System**: Interactive commenting on articles with user-specific ownership.
- **User Profiles**: Personalized user profiles linked to account data.
- **Clean Architecture**: Organized into Controllers, Models, Data, Repository, and Service layers for high maintainability.
- **Database**: Entity Framework Core with MySQL (Pomelo provider).
- **API Documentation**: Integrated Swagger UI for easy endpoint testing.

## 🛠 Tech Stack

- **Framework**: [.NET 8](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Database**: [MySQL](https://www.mysql.com/)
- **ORM**: [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- **Documentation**: [Swagger (Swashbuckle)](https://github.com/domaindrivendev/Swashbuckle.AspNetCore)
- **JSON Handling**: [Newtonsoft.Json](https://www.newtonsoft.com/json)

## ⚙️ Getting Started

### Prerequisites
- .NET 8 SDK
- MySQL Server (Local or Docker)

### Setup Instructions

1. **Clone the Repository**
   ```bash
   git clone <repository-url>
   cd WebApplication1
   ```

2. **Configure Settings**
   - Rename `appsettings.Example.json` to `appsettings.json`.
   - Update the `DefaultConnection` string with your MySQL credentials.
   - Set a secure `SigningKey` for JWT.

3. **Database Migrations**
   Ensure your MySQL server is running, then apply the migrations:
   ```bash
   dotnet ef database update
   ```

4. **Run the Application**
   ```bash
   dotnet run --launch-profile http
   ```
   The API will be available at `http://localhost:5072`.
   The Swagger UI can be accessed at `http://localhost:5072/swagger`.

## 🔒 Security

This project uses JWT for authentication. To access protected endpoints, use the `/api/Account/user/login` or `/api/Account/user/register` endpoints to obtain a token, then include it in the `Authorization` header as `Bearer <token>`.

## 🤝 Contributing

Feel free to open issues or submit pull requests for any improvements or bug fixes.
