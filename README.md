# Blog Page – Setup Instructions

## 1. MySQL Setup

Create the database in MySQL:
```sql
CREATE DATABASE blogdb;
```

## 2. Update Connection String

Edit `appsettings.json` and fill in your MySQL credentials:
```json
"DefaultConnection": "Server=localhost;Port=3306;Database=blogdb;User=root;Password=yourpassword;"
```

## 3. Restore & Run

```bash
dotnet restore
dotnet run
```

> The app auto-applies migrations on startup, so the `BlogPosts` table is created automatically.

## 4. Features Added

| Feature | URL |
|---------|-----|
| Blog post list | `/Blog` |
| New post form | `/Blog/Create` |
| View full post | `/Blog/Details/{id}` |
| Delete post | POST `/Blog/Delete/{id}` |

Buttons are also available on the **home profile page** (`/`).

## 5. Files Added/Changed

- `SimpleMVCApp.csproj` — added EF Core + Pomelo MySQL packages
- `Data/AppDbContext.cs` — EF Core DB context
- `Models/BlogPost.cs` — Blog post model
- `Controllers/BlogController.cs` — CRUD controller
- `Views/Blog/Index.cshtml` — post list with New/View/Delete buttons
- `Views/Blog/Create.cshtml` — new post form
- `Views/Blog/Details.cshtml` — full post view with delete
- `Migrations/` — initial migration (auto-applied on startup)
- `appsettings.json` — MySQL connection string
- `Program.cs` — registered DbContext, auto-migrate on startup
- `Views/Home/Index.cshtml` — added Blog buttons to profile page
