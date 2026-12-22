# SQL Server T-SQL Practice Workbook

A reorganized collection of SQL Server bootcamp exercises, query practice, stored-procedure attempts, and a small hotel-booking schema exercise. This repository is a **learning workbook**, not a production application or a production-ready database design.

The original SQL statements are preserved byte-for-byte. The changes in this update are the learning structure, clearer file names, documentation, and one separate corrected DDL reference example. Existing exercises and solutions remain available so their original progression can still be studied.

## Learning path

| Stage | Folder | Topics | Database required |
|---|---|---|---|
| 1 | `01-foundations/` | DDL, keys, relationships, identity columns, inserts, joins, subqueries, aggregates, HR reporting | `HumanResourcesDb` |
| 2 | `02-data-migration/` | Importing Northwind data into a separate sales schema, `INSERT ... SELECT`, `UPDATE`, and `MERGE` | `Northwind` plus a prebuilt target `sales` schema |
| 3 | `03-advanced-querying/` | CTEs, pagination, CASE expressions, PIVOT, AdventureWorks reporting | `HumanResourcesDb` and `AdventureWorks2019` |
| 4 | `04-stored-procedures/` | Cursors, transactions, TRY/CATCH, manufacturing work orders and routing | Custom `sales` schema and `AdventureWorks2019` |
| 5 | `05-mini-project-hotel-booking/` | Relational modeling, booking/order tables, constraints and foreign keys | A scratch SQL Server database |

See [`STUDY_PLAN.md`](STUDY_PLAN.md) for a suggested sequence and [`MATERIALS_MAP.md`](MATERIALS_MAP.md) for the original-to-new file mapping.

## Requirements

- Microsoft SQL Server. SQL Server 2019 or later is the recommended environment for the included `AdventureWorks2019` exercises.
- SQL Server Management Studio (SSMS), Azure Data Studio, or another SQL Server-compatible query editor.
- A `HumanResourcesDb` database with the `hr` tables and sample rows expected by the Day 1 and Day 3 scripts. The repository includes an HR table-creation exercise, but it does **not** include a complete HR data seed.
- The `Northwind` sample database for the migration exercise.
- The `AdventureWorks2019` sample database for the AdventureWorks exercises and manufacturing stored procedure.
- The Day 4 cursor exercise also assumes a custom `sales.orders` / `sales.orders_detail` schema that is not defined in this repository.

The sample databases are prerequisites; they are not bundled here. Do not run migration or procedure scripts until the required tables and columns exist in your own practice database.

## How to use this workbook

1. Create a **disposable practice database**. Do not use a production or shared database.
2. Read the database prerequisites for the script you are opening.
3. Try the query yourself before looking at the solution sections already present in the original quiz files.
4. Execute scripts in small sections. Several files contain exploratory `SELECT` statements and some contain statements that create or modify permanent objects.
5. Record what you expected, what SQL Server returned, and how you corrected the query.
6. Use [`REVIEW_NOTES.md`](REVIEW_NOTES.md) to understand known syntax, logic, rerun, and data-safety issues in the preserved exercises.

## Reference example

`reference-solutions/01-create-hr-schema-syntax-fixed.sql` is a separate syntax-corrected version of the HR table DDL. It fixes the obvious schema/constraint syntax issues without changing the original exercise file. Run it only in an empty scratch database; it creates permanent tables and is not an idempotent migration.

## Session recording

The Day 5 Zoom recording archive is included in `private-assets/` for personal reference. That directory is intentionally Git-ignored because a meeting recording may contain other participants' voices, images, names, or other personal information. Review consent and sharing rights before making any recording publicly accessible.

## Repository boundaries

- This is practice material. It does not include an application, deployment configuration, automated database tests, or production database migrations.
- The SQL is T-SQL for Microsoft SQL Server; it is not intended to run unchanged on PostgreSQL, MySQL, or SQLite.
- No license was present in the uploaded source archive. No license has been invented or added.
