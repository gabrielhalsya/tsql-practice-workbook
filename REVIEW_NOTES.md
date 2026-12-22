# Review Notes and Known Issues

These notes describe issues found during static inspection of the original practice files. The original SQL files have intentionally not been silently rewritten. Use a disposable database and test each statement before relying on its result.

## General execution safety

- The scripts use permanent database objects and assume specific schemas/tables already exist. They are not a single sequential setup script.
- `DELETE`, `DBCC CHECKIDENT`, `ALTER TABLE`, `IDENTITY_INSERT`, `MERGE`, and procedure execution can change data or schema. Run them only against a scratch copy.
- Several scripts reference `HumanResourcesDb`, `Northwind`, or `AdventureWorks2019`; those databases are not included in this repository.

## Findings by file

### `01-foundations/01-create-hr-tables.sql`

- The file assumes the `hr` schema already exists; it does not create it.
- `ALTER TABLE hr.countries ADD constarint ...` contains a misspelling (`constarint`) and uses `REFERENCES` where a unique constraint definition is expected. The separate corrected reference file demonstrates valid syntax.
- The final `DELETE FROM hr.employees` and `DBCC CHECKIDENT` statements are data-changing reset commands, not part of table creation. Keep them separate from schema setup.
- The `job_history` table is created without foreign-key constraints in the original exercise. Treat that as a modeling discussion rather than assuming referential integrity is enforced.

### `01-foundations/02-insert-and-identity-practice.sql`

- `DELETE FROM hr.regions` removes every row in that table. The following identity reseed changes the next identity value. Do not run this on a database containing data you need.
- The script assumes the HR tables already exist and that referenced region rows are valid before inserting a country.

### `01-foundations/03-joins-subqueries-and-aggregates.sql`

- The two `SELECT INTO TableA` / `SELECT INTO TableB` statements create persistent tables. A second run in the same database will fail unless those tables are removed or renamed.
- Several query fragments assume that HR sample data exists. The file is a collection of exercises, not an idempotent setup script.

### `01-foundations/04-hr-analytics-quiz-solutions.sql`

- Questions 13 and 14 compare each employee's hire date against a set of department-level minimum/maximum dates, but the subqueries are not correlated by department. A date from one department can therefore match an employee from another department. A correlated subquery or a CTE joined by `department_id` is a better pattern.
- Question 15 groups by `first_name` and `hire_date`, rather than the employee key. Different employees with the same first name and hire date can be combined.
- Some questions use inner joins while other report-style questions use left joins. Check whether entities with zero related rows should appear in the result.

### `02-data-migration/01-northwind-to-sales-migration.sql`

- The script assumes the target `sales` tables and columns already exist, and it alters those tables without checking whether the columns have already been added. It is not safe to rerun unchanged.
- The scalar subquery that maps a customer city to `hr.locations.location_id` can return multiple rows when more than one location matches the city text.
- The `MERGE` for order details matches on `ordet_order_id` alone. An order normally has multiple detail rows, so the match key is not sufficient to identify a detail row. Review the intended composite key (typically order plus product) before using this as a real migration.
- The order-detail `MERGE` insert references source column names without consistently qualifying them with the `src` alias.
- `IDENTITY_INSERT` should be turned off even when an insert fails; a robust migration should use TRY/CATCH and controlled transactions.

### `03-advanced-querying/01-cte-pagination-and-pivot.sql`

- The first PIVOT statement ends without a table alias for the PIVOT result; SQL Server requires an alias.
- The final PIVOT example lists `[Sept]`, while the CASE expression emits `Sep`; that column will not receive the September values.
- The `SELECT TOP` examples do not use `ORDER BY`, so the selected rows are not deterministic.
- `OFFSET` represents a number of rows to skip, not a page number. For page-based input, calculate the offset as `(pageNumber - 1) * pageSize`.

### `03-advanced-querying/02-adventureworks-week-1-quiz-solutions.sql`

- Some joins connect several one-to-many tables (for example, person, email, phone, and address). This can multiply rows. Decide whether the result should show one row per person or one row per related record, and aggregate or rank related rows when a single row is required.
- The exercises assume the `AdventureWorks2019` sample database and its standard schema.

### `04-stored-procedures/01-update-summary-order-cursor-exercise.sql`

- The cursor query has a trailing comma after `order_id`, making the SELECT invalid.
- The loop checks `@@FETCH_STATUS` before the first `FETCH NEXT`; the first fetch should occur before checking the fetch status.
- The procedure's `@pageNumber` is passed directly to `OFFSET`, so it behaves as a row offset, not a one-based page number.
- The script assumes custom `sales.orders` and `sales.orders_detail` tables that are not defined in this repository.

### `04-stored-procedures/02-create-work-order-routing-exercise.sql`

- The work order is committed in one transaction and its routing rows are written in a second transaction. If routing fails, the work order can remain committed without its routing records. Consider a single transaction around both operations.
- The lookup `FROM Production.WorkOrder WHERE ProductID = @productId` can return multiple work orders for the same product. Capture the identity of the row inserted by this execution (for example, with `SCOPE_IDENTITY()` or `OUTPUT`) instead.
- The parameter `@stockedQty` is inserted into `ScrappedQty`. Confirm whether this is intended or a naming/column mismatch.
- The procedure assumes AdventureWorks manufacturing tables and suitable product/location rows exist.

### `05-mini-project-hotel-booking/01-booking-schema-draft.sql`

- This is a schema draft only. It contains no seed data, stored procedures, application code, or end-to-end booking workflow.
- The `boor_total_ammount` column name appears to contain a spelling error. Fixing it would require a deliberate schema rename/migration if the draft has already been used.
- Review whether money-valued columns should use `DECIMAL(p,s)` rather than `MONEY` / `SMALLMONEY`, and define explicit rules for date ranges, amounts, and quantities. These are design decisions, not automatically applied changes.
- The `booking_order_detail` table has a composite primary key and a separate unique constraint on `borde_id`, allowing other tables to reference `borde_id` alone. Confirm that this is the intended key design.
- Several columns are nullable even when the business process may require a value. Specify requiredness from the booking rules before changing the schema.

## What was not verified

No SQL Server instance or sample databases were available during packaging. The SQL was reviewed statically; scripts were not executed against SQL Server, and no claim is made that every preserved exercise runs successfully as-is.
