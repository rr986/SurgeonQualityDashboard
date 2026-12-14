# Surgeon Quality Dashboard

A .NET 9 Blazor Server application using MudBlazor and Entity Framework Core with SQL Server. It displays surgeon procedure records, preserves original source values alongside corrections, and saves complication descriptions.

## Run

1. Install a .NET 9 SDK and make a SQL Server database available.
2. Supply the connection string using `ConnectionStrings__DefaultConnection` or `SQD_DB_CONNECTION_STRING`. Never commit credentials.
3. Apply the existing EF migrations using `dotnet ef database update` (requires the EF CLI tool).
4. For development, set `ASPNETCORE_ENVIRONMENT=Development` and `SQD_DEV_USERNAME` to a synthetic surgeon's NetworkId in your demo database. If unset, the development identity is `demo-surgeon`. Production uses Windows Negotiate authentication. A matching surgeon record must exist before procedure records are displayed.
5. Run `dotnet run`.

Use synthetic records in a local database. This repository does not include a production database or clinical records.

## Repaired behavior

- Synchronous and asynchronous procedure retrieval use the same projection and filtering.
- Date ranges include the entire end date. Deleted procedures and correction records are excluded.
- The newest correction is selected deterministically, including intentional empty text. Original imported text is retained separately.
- Correction text and complication updates are written in one `SaveChangesAsync` transaction.
- Raw-data edits save the row that lost focus rather than relying on the table's selected row.
- Dashboard counts and specialty filters are derived from loaded procedure records. Mock scoring and classification totals were removed because this schema does not yet implement that workflow. Description groups are not standardized clinical classifications.
- The table displays pages of loaded records. This is UI pagination, not database pagination; a future large-data implementation should add server-side paging.

## Verify

Run `dotnet test Tests/SurgeonQualityDashboard.Tests.csproj`. Tests use an isolated in-memory SQLite relational database with synthetic records, not a production SQL Server instance. They cover date boundaries, filtering, newest corrections, blank edits, source preservation, complication removal/recreation, and explicit validation errors.

`dotnet build` compiles Razor components and the application. Windows authentication, SQL Server deployment, and browser interactions require separate integration testing in the target environment. Role/access-policy enforcement and concurrent editing should be reviewed before using the prototype with real clinical records.
