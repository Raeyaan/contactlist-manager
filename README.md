# ContactList Manager

An **ASP.NET Core MVC** web application built with **C# / .NET 8** and **Entity Framework Core 8** for managing contacts and categories with server-side validation, slugged routes, SQL Server persistence, and automated **xUnit** tests.

## Features

- **Full CRUD Contact Management:** create, view details, edit, and delete contacts categorized as `Friend`, `Family`, or `Work`.
- **Clean MVC Routing & Slugs:** lowercase SEO-friendly routes (`/contact/detail/{id}/{slug}`, `/contact/edit/{id}/{slug}`, `/contact/delete/{id}/{slug}`) with explicit `404 NotFound` handling for missing records.
- **Validation & Data Integrity:** `DataAnnotations` validation for required fields, phone format (`NNN-NNN-NNN`), email format, and category range, plus EF Core migrations and seed data.
- **Automated Testing & CI:** `ContactList.Tests` (`xUnit` + EF Core InMemory) testing controller CRUD behavior, eager loading, sorting, `404` handling, and validation rules, executed automatically via [`.github/workflows/ci.yml`](.github/workflows/ci.yml).

## Tech Stack

- **Language & Runtime:** C#, .NET 8 LTS
- **Framework & ORM:** ASP.NET Core MVC, Razor Views, Entity Framework Core 8 (SQL Server)
- **Frontend:** Bootstrap 5, jQuery Validation
- **Testing & CI:** xUnit, EF Core InMemory, GitHub Actions

## Quickstart

### Build & Run Tests

```bash
dotnet restore ContactList.sln
dotnet build ContactList.sln --configuration Release
dotnet test ContactList.sln --configuration Release
```

### Run the Web Application Locally

1. Update the `ConnectionStrings:ContactContext` value in `ContactList/appsettings.json` (or via User Secrets / environment variables) to point to your SQL Server instance.
2. Apply Entity Framework Core migrations and start the app:

```bash
dotnet ef database update --project ContactList
dotnet run --project ContactList
```

## Project Structure

```text
ContactList.sln
├── ContactList/
│   ├── Controllers/        # HomeController & ContactController (CRUD + slug routes)
│   ├── Migrations/         # EF Core database migrations
│   ├── Models/             # Contact, Category, ContactContext (seed data)
│   ├── Views/              # Razor MVC views (Index, Detail, Edit, Delete)
│   └── Program.cs          # DI setup & top-level MVC route configuration
├── ContactList.Tests/
│   └── ContactListTests.cs # xUnit controller & validation test suite
└── .github/workflows/
    └── ci.yml              # GitHub Actions .NET 8 build & test pipeline
```
