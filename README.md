# Campus — Student Management

ASP.NET Core MVC sample on .NET 10 with EF Core and SQLite. Includes server-side student search, pagination (5 per page), student profiles and validated JPG/PNG photo uploads.

## Run

Requirements: .NET 10 SDK.

```sh
dotnet restore
dotnet run
```

Open the local URL printed by `dotnet run`. On first launch the app creates `students.db` and inserts six demonstration students. The SQLite connection is configured in `appsettings.json`.

Uploaded images are stored under `wwwroot/uploads` with generated GUID names. The application enforces a 2 MiB limit, extension, content type and JPEG/PNG file signature checks.

## Database

The current empty-workspace setup uses `EnsureCreated()` at startup, so the database schema is created automatically and is not managed by EF migrations. To switch to migrations for future schema changes, install `dotnet-ef` and replace `EnsureCreated()` with `Migrate()` before creating the initial migration.

```sh
dotnet tool install --global dotnet-ef --version 10.0.14
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Assignment screenshot checklist

1. Student search results for a name.
2. Empty search result state.
3. First page showing at most five students.
4. Second page with the search parameter retained (if filtering results in multiple pages).
5. Student profile after uploading a JPG or PNG.
6. Validation message after attempting an oversized file or a forbidden format.

No screenshots are included: capture them from the running app during the demonstration.
