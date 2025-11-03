SewaApp is a simple CRUD web API built with .NET 8 and Entity Framework Core.

## 🚀 Features
- Create, Read, Update, and Delete (CRUD) operations for rental data
- DTO pattern for clean API structure
- Swagger UI for API testing
- PostgreSQL database support
- JWT and Refresh Token

## 🛠️ Requirements
- .NET 8 SDK
- PostgreSQL
- JetBrains Rider / Visual Studio / VS Code

## ⚙️ Setup
### Clone Repo
```
git clone https://github.com/mademanik/DotnetSewaApp.git
cd DotnetSewaApp
```
### Run Database via docker
```
cd docker/sewa-app-postgres
docker compose up =d
```

### Run App
```
dotnet restore

dotnet user-secrets set "JWT:secret" "your-32-characters-long-super-strong-jwt-secret-key" 
sample secret : 12345678901234567890123456789012

dotnet ef database update

dotnet run
```

### Done, Test api collection inside postman directory