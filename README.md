# Application Builder (ReqVeri)

A self-service platform where any client describes the application they need. Step 1 collects the business
requirements (BRD) from the Application Requirements Template, checks them against 22 completeness gates, and only
an approved, complete BRD moves on to technical design and build.

## Status

Milestone 1 (foundation):

- Sign-up and sign-in with two roles: **Client** (owns their projects) and **Admin** (manages users, reads every
  project read-only; every Admin view is logged).
- Application projects with a versioned BRD. Sections 1 to 14 of the template are rendered as forms from
  `BrdTemplate`, so the template is defined in one place.
- The completeness check runs the structural part of all 22 gates. Gates that also need judgement show
  "Awaiting AI review" until the AI review arrives (milestone 3). Only a real pass counts; there are no overrides.
- An audit log of every change, check, and Admin action.

Next: document intake from Word, Excel, and Google Drive (milestone 2), AI review and gap analysis (milestone 3),
process maps, sign-off, and versioning (milestone 4).

## Structure

```
src/
  ReqVeri.Domain/          BRD template, document model, entities
  ReqVeri.Application/     Completeness gates, service interfaces
  ReqVeri.Infrastructure/  EF Core + PostgreSQL, services, migrations
  ReqVeri.Web/             Blazor web app (interactive server), ASP.NET Core Identity
tests/
  ReqVeri.Domain.Tests/
  ReqVeri.Application.Tests/       one or more tests per gate
  ReqVeri.Infrastructure.Tests/    access rules and storage, against a real PostgreSQL
```

## Put it online (Render, free)

`render.yaml` describes a free web service and a free PostgreSQL database.

1. Sign in at https://dashboard.render.com with GitHub.
2. New > Blueprint, pick this repository (and the branch to deploy).
3. Enter the Admin email and password when asked, then Apply.
4. When the deploy finishes, open the `onrender.com` link of the `reqveri` service.

Free limits: the app sleeps after 15 minutes idle (about a minute to wake), and the free database expires after 30 days.

## Try it with Docker

Requirements: Docker Desktop.

```bash
docker compose up --build
```

Open http://localhost:8080. Sign in as the local Admin (`admin@local.test` / `Admin-local-123`, or set
`ADMIN_EMAIL` and `ADMIN_PASSWORD` before starting), or choose "Create account" to sign up as a Client.
These demo passwords are for your own computer only. Data is kept in a Docker volume; `docker compose down -v` deletes it.

## Run locally without Docker

Requirements: .NET 10 SDK and PostgreSQL 14 or later.

```bash
export ConnectionStrings__DefaultConnection="Host=localhost;Database=reqveri;Username=reqveri;Password=..."
export Database__MigrateOnStartup=true
# The first Admin account. Keep these out of the repository.
export SeedAdmin__Email=admin@example.com
export SeedAdmin__Password='a-long-password'
dotnet run --project src/ReqVeri.Web
```

Anyone who registers becomes a Client. There is no email provider yet: in this release the confirmation link is shown
on screen after registering.

## Tests

```bash
export REQVERI_TEST_POSTGRES="Host=localhost;Username=reqveri;Password=..."   # database tests are skipped without it
dotnet test
```

Migrations: `dotnet tool restore`, then
`dotnet ef migrations add <Name> --project src/ReqVeri.Infrastructure --startup-project src/ReqVeri.Web --output-dir Data/Migrations`.
