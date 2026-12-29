# Database changes

The visual redesign keeps the existing meal schema and data. The inventory HTML is a design reference; its branch, stock, and demo-storage models are not part of this application.

- `001_initial_schema.sql` is the complete SQL Server baseline generated from the current shared EF model. Apply it only to a new empty database. It contains no user records, passwords, or demo data.
- `normalize.sql` is the transactional compatibility change for a verified imported copy. It normalizes legacy roles, order/payment states, menu/dish values, and food traits. It leaves IDs, amounts, hashes, timestamps, and relationships intact.
- `MealPlan.Domain/AppDbContextModels` remains the canonical entity mapping, including optimistic concurrency checks for order updates and pickup.
- `Meals.DataTool` provides inventory, isolated initialization, verified copying, and schema generation. No database is reset on web/API startup.

Regenerate the baseline after intentional entity changes:

```powershell
dotnet run --project Meals.DataTool -- schema MealPlan.Api/appsettings.json database/001_initial_schema.sql
```

Review and keep future incremental schema changes in this directory, in sequence, with their verification and rollback instructions. Do not apply a new baseline over an existing database. Use the main README's backup, copy, normalization, verification, and cutover workflow for existing data.

Verification: the baseline was executed against the separate empty `MealsCombinedSchemaCheck_20261225` database and created 10 tables and 15 foreign keys. `MealsCombinedDevelopment` was not reset by this verification.
