# Meals

The customer and admin applications now run through one MVC website with customer, admin, and kitchen sections, a shared API, and one SQL Server data model. The original source folders and archives remain unchanged.

## Overview and design

SmartCanteen connects administrators, customers/employees, and kitchen staff through the existing meal workflow. The supplied `smart_inventory_management_system.html` provides the visual direction: a dark slate sidebar, indigo navigation and actions, a white page header, rounded summary cards, clean tables, and responsive navigation. Its inventory demo actions and in-browser sample storage are not used. Real roles, permissions, forms, APIs, and SQL Server records continue to drive the application.

All sections share `Meals.Web/Views/Shared/_AppLayout.cshtml`, `wwwroot/css/site.css`, and `wwwroot/js/app-shell.js`. Existing customer/admin/kitchen layout names forward to that shared shell. Navigation is based on the signed-in user's authorized role; it cannot switch a customer's permissions to admin. On small screens the sidebar opens with the menu button, closes with the backdrop or Escape, and exposes the current page to assistive technology.

```mermaid
flowchart LR
    Browser[Customer / employee / admin / kitchen] --> Web["Meals.Web<br/>Role-specific MVC screens"]
    Web -->|Server-to-server API requests| API["MealPlan.Api<br/>JWT and permissions"]
    API --> Domain["MealPlan.Domain<br/>Shared business rules and EF model"]
    Domain --> DB[("SQL Server<br/>MealsCombinedDevelopment")]
    Tool["Meals.DataTool<br/>Inventory / copy / schema"] --> DB
```

## Meal workflow

1. **Set up.** An administrator manages staff accounts, foods and availability. Customers register themselves; employees and kitchen staff use their assigned accounts.
2. **Plan and publish.** The administrator saves a daily menu with main/substitute dishes and an ordering cutoff. Customers see published menus only.
3. **Choose a meal.** A customer or employee signs in, reviews preferences and recommendations, and orders a dish. Employees receive company-covered meals and can skip; customers choose quantities and pay at pickup. Orders can be edited or cancelled before cutoff while still eligible.
4. **Prepare.** Kitchen staff view cooking totals and export summaries from the same saved orders. Cancelled and skipped meals do not contribute to preparation totals.
5. **Collect and pay.** The customer presents a QR ticket or order code. Kitchen staff verify the order, confirm CASH/KPAY payment when required, and mark pickup. Repeated or concurrent collection cannot successfully collect the same order twice.
6. **Review.** The user sees the updated history and may rate a collected meal. Administrators see feedback, revenue, and order analytics.

```mermaid
flowchart TD
    A[Admin manages accounts and foods] --> B[Create menu and cutoff]
    B --> C[Publish menu]
    C --> D[User reviews menu and preferences]
    D --> E{Employee skips?}
    E -->|Yes| S["SKIPPED<br/>No meal to prepare or collect"]
    E -->|No| F[CONFIRMED order and QR ticket]
    F --> G{Edit or cancel before cutoff?}
    G -->|Edit| F
    G -->|Cancel| X[CANCELLED]
    G -->|Continue| H[Kitchen cooking summary]
    H --> I[Scan QR or enter order code]
    I --> J{Payment required?}
    J -->|Yes| K[Confirm CASH or KPAY]
    J -->|Company covered / already paid| L[Confirm pickup]
    K --> L
    L --> M["PICKED_UP<br/>Repeat pickup blocked"]
    M --> N[Order history and feedback]
    N --> O[Admin analytics]
```

## Database structure and changes

The visual redesign requires no new tables and does not reset the database. Database scripts remain in the project under `database/`: `001_initial_schema.sql` is the generated baseline for a new empty SQL Server database; `normalize.sql` is the transactional legacy-value normalization for a verified import copy. `database/README.md` explains how to regenerate, review, and apply them. The shared EF model remains in `MealPlan.Domain/AppDbContextModels`.

```mermaid
erDiagram
    TblUsers ||--o{ TblDailyMenus : creates
    TblDailyMenus ||--o{ TblDailyMenuItems : contains
    TblFoods ||--o{ TblDailyMenuItems : offered_as
    TblUsers ||--o{ TblOrders : places
    TblDailyMenus ||--o{ TblOrders : receives
    TblFoods o|--o{ TblOrders : selected_food
    TblUsers ||--o{ TblUserPreferences : chooses
    TblPreferences ||--o{ TblUserPreferences : selected_preference
    TblFoods ||--o{ TblFoodAllergens : tagged_with
    TblPreferences ||--o{ TblFoodAllergens : allergen
    TblOrders ||--o| TblMealFeedbacks : rated_once
    TblUsers ||--o{ TblMealFeedbacks : writes
    TblFoods ||--o{ TblMealFeedbacks : rated_food
    TblOrders o|--o{ TblQrCheckinLogs : scan_attempts
    TblUsers ||--o{ TblQrCheckinLogs : scans
```

Menus, order history, QR logs, food records, preferences, and accounts remain in MSSQL. Existing password compatibility, identity-preserving copy tools, and rollback guidance below still apply. No branch, product-stock, or localStorage inventory tables were introduced by applying the reference design.

## Run locally

Prerequisites: .NET 10 runtime/compatible SDK and the local default SQL Server instance. The configured development connection uses Windows authentication through `lpc:localhost`, database `MealsCombinedDevelopment`.

From `D:\slh\proj\Meals`:

```powershell
dotnet build Meals.slnx
dotnet run --project MealPlan.Api --launch-profile http
```

In a second terminal:

```powershell
dotnet run --project Meals.Web --launch-profile http
```

Open http://localhost:5033. The API listens at http://localhost:5138. The HTTP web launch profile points to that API. HTTPS profiles use https://localhost:7153 and https://localhost:7108; use a trusted development certificate for those profiles. Certificate validation is enabled.

During the design update, drive D ran out of space. Only generated build outputs were cleaned; source files and database records were retained. Verification builds were moved to the current chat's `work/build` directory on C. If D is still low on space, use an artifacts directory on C for both building and running:

```powershell
$mealsBuild = Join-Path $env:TEMP 'MealsBuild'
dotnet build Meals.slnx --artifacts-path $mealsBuild
dotnet run --project MealPlan.Api --artifacts-path $mealsBuild --no-build --launch-profile http
# In another terminal, set the same $mealsBuild value and run:
dotnet run --project Meals.Web --artifacts-path $mealsBuild --no-build --launch-profile http
```

The JWT signing key has been generated in the current Windows user's .NET user secrets, under `meals-combined-api-local`. It is not stored in the repository. On another machine, configure `Jwt:Key` with at least 32 random UTF-8 bytes using .NET user secrets or a deployment secret store. The issuer and audience are configured in the API settings. Override `ConnectionStrings:DefaultConnection` when using another SQL Server.

## Development accounts

These accounts exist only in the newly created development database. Their shared demo password is `123456`.

| Role | Email |
| --- | --- |
| Admin | admin@company.com |
| Kitchen | kitchen@company.com |
| Employee | emp1@company.com |
| Customer | cust1@gmail.com |

The database contains four demo foods, twelve preference entries, a published sample menu, and records created by integration tests. The original seed routine is available only through the local data tool; there is no public demo-seeding API. Do not deploy these demo credentials to production.

To initialize the designated development database on a new machine:

```powershell
dotnet run --project Meals.DataTool -- init-demo MealPlan.Api/appsettings.json
```

The tool refuses demo initialization for a database other than `MealsCombinedDevelopment`. It does not erase or reset an existing database.

## Project structure

| Project | Responsibility |
| --- | --- |
| Meals.Web | Unified login, role-specific MVC screens, protected forms, API clients |
| MealPlan.Api | Shared JWT authentication, authorization, customer/admin APIs |
| MealPlan.Domain | Shared EF model, account compatibility, customer and admin services/DTOs |
| Meals.DataTool | Read-only inventory, isolated development initialization, password checks, verified database copying |

Customer compatibility endpoints use `/api/user/*`; admin compatibility endpoints use `/api/admin/*`. Existing root endpoints remain available, with order and pickup mutations delegated to the shared services. Compatibility prefixes preserve the source response formats; they are adapters inside one API, not separate backends. Unified authentication supports `/api/auth`, `/api/user/auth`, and `/api/admin/auth`.

Roles use `ADMIN`, `KITCHEN`, `EMPLOYEE`, and `CUSTOMER`; legacy `External` means the original external customer role. Orders use `CONFIRMED`, `CANCELLED`, `SKIPPED`, and `PICKED_UP`, with `UNPAID`, `PAID`, or `COMPANY_COVERED` payment states. Legacy values must be normalized on an imported copy before cutover.

Password verification supports the original BCrypt, salted PBKDF2, and root SHA256 formats. Successful login upgrades a legacy hash to ASP.NET Core Identity's password hasher without changing the account ID or requiring a password reset. New accounts and password changes use the same hasher. API requests recheck whether the account is active and still has the token's role.

Menu dates, cutoff times, and legacy database timestamps remain business-local wall-clock values. Both hosts use `BusinessTimeZone` when supplied, otherwise the host's local timezone. Configure the same timezone in both hosts on deployment. JWT expiration remains UTC. Historical timestamps are not silently shifted.

## Features

Customer screens retain registration/login, profile and password changes, dietary preferences, menu recommendations, ordering, editing/cancellation, QR tickets, history, and feedback. Admin screens retain accounts, food creation/status management, menu creation/editing/publishing, dashboards, and feedback analytics. Kitchen screens retain cooking summaries, CSV/Excel exports, QR scanning/manual order lookup, payment confirmation, and pickup.

The food-update API is preserved at `PUT /api/admin/food/{foodId}`. The source admin screen exposes creation and activation; it did not include a food-edit form. QR camera scanning requires browser camera access and a secure context (localhost or HTTPS). Charts, QR rendering/scanning, and some source images depend on their original external URLs.

## Existing data and migration

All three original API configurations referred to `SmartCompanyCanteenDB`. That database was absent on the connected local SQL Server, and no SQL backup, MDF, or SQL data script was found in either source directory. **No pre-existing business data was imported or claimed to be migrated.** Other databases on the instance were left unchanged. If original records exist on another instance, provide its connection locally or restore its backup to a separate source database before importing.

Inventory a source without printing passwords, hashes, or connection secrets:

```powershell
dotnet run --project Meals.DataTool -- inventory path/to/source-settings.json
```

For a rehearsal or final offline copy, stop all writers first, take an independent SQL Server backup, and copy into a new database on the same SQL Server instance:

```powershell
dotnet run --project Meals.DataTool -- clone path/to/source-settings.json MealsCombinedImport_001
```

The tool refuses an existing destination. It preserves IDs, passwords, timestamps, amounts, relationships, and all mapped columns; checks both directions with SQL `EXCEPT`; and commits table inserts in one transaction. Unknown source roles block copying. Database creation itself is outside the data transaction; if a copy fails, the source stays intact and the empty destination may remain. Inspect it and use a new destination name for another attempt.

Run `database/normalize.sql` only against that verified copy, with writers stopped. The script normalizes role, order, payment, menu, dish, and food values inside a transaction and refuses unknown role/order states. It does not delete records or change IDs, passwords, or timestamps. Verify counts, representative histories, login for each password format, financial totals, and menu/pickup behavior before changing the API connection string. Copy uploaded food images separately from their source web/API roots, retaining referenced paths.

`MealsCombinedRehearsal_20261225` was created from the development database and verified across all ten tables. Normalization was successfully rehearsed there. This confirms the tooling on development data, not the unavailable original database.

If the applications actually have distinct databases, do not concatenate them or merge users by email. Resolve identity/key/business-record collisions and define explicit mappings first. The copy tool intentionally handles one complete source; it does not silently combine conflicting sources.

Rollback before new traffic: point the API back to the untouched source and restore the previous application version. After new writes have reached the target, stop writers and reconcile those writes before rolling back; switching the connection alone would lose new records. Rotate signing keys to invalidate outstanding tokens at cutover. Existing users sign in again with their original passwords.

## Verification

With both local HTTP hosts running against the development database:

```powershell
python tests/integration.py
dotnet run --project Meals.DataTool -- self-test
```

The integration script adds synthetic records to `MealsCombinedDevelopment`; never run it against production. It covers authentication/role routing, protected pages/forms, account deactivation, menus and draft visibility, preferences, ordering/editing/cancellation, cutoff checks, ownership of QR tickets, kitchen totals/exports, payment, repeat/concurrent pickup, feedback, and analytics. The password check covers all supported legacy formats, new Identity hashes, incorrect passwords, and malformed hashes. Copying and normalization were also exercised on the separate SQL rehearsal database.

The current combined solution builds with no warnings or errors. Integration and development setup are complete; importing unavailable original data and a production cutover remain dependent on access to the original database and deployment environment.

After the reference design was applied, all 54 integration checks passed again. Browser checks covered the admin dashboard and customer menu at desktop/mobile widths, role-specific navigation, opening/closing the mobile sidebar, Escape returning keyboard focus, and absence of horizontal page overflow at 390 px. The saved SQL baseline was applied to the separate empty `MealsCombinedSchemaCheck_20261225` database and produced ten tables and fifteen foreign keys. The redesign does not change the existing development database schema or reset its data.
