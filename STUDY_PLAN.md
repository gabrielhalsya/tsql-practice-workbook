# Suggested Study Plan

Work through the material in order. The original `Day1`–`Day5` labels are retained in the file map, but the folders below group exercises by subject so the workbook can be revisited later.

## 1. Relational foundations

Start with `01-foundations/01-create-hr-tables.sql`. Identify each primary key, foreign key, nullable column, identity column, and cascade rule. Then use `02-insert-and-identity-practice.sql` to practice inserts and identity behavior.

Before executing the insert exercise, read the review notes: it includes a statement that deletes rows from `hr.regions` and a reseed command. Keep this inside a disposable database.

## 2. Querying and aggregation

Use `03-joins-subqueries-and-aggregates.sql` to compare inner, left, and right joins; scalar and multi-row subqueries; date functions; grouping; and HAVING. Then attempt each question in `04-hr-analytics-quiz-solutions.sql` without looking at the existing query first.

For each result, check whether the question requires retaining rows with no related records. That determines whether an outer join is needed. Also check whether a count should use `COUNT(*)` or `COUNT(non_nullable_key)`.

## 3. Migration patterns

Read `02-data-migration/01-northwind-to-sales-migration.sql` in sections. Trace how source IDs are copied, how target IDs are mapped, and where `IDENTITY_INSERT` is enabled. Do not run it against important data: it assumes a particular target schema and is not an idempotent migration.

## 4. Advanced reporting

Use `03-advanced-querying/01-cte-pagination-and-pivot.sql` to practice common table expressions, `OFFSET/FETCH`, and `PIVOT`. Then solve the questions in `02-adventureworks-week-1-quiz-solutions.sql` against `AdventureWorks2019`. For each PIVOT, write down the input rowset and the columns that become output columns.

## 5. Stored procedures and transactions

Study both files in `04-stored-procedures/`. The cursor exercise is intentionally preserved as a practice attempt and has structural issues documented in `REVIEW_NOTES.md`. The work-order procedure exercise demonstrates TRY/CATCH and transactions, but it uses two separate transactions; consider how you would make the operation atomic.

## 6. Mini project: hotel booking schema

Review `05-mini-project-hotel-booking/01-booking-schema-draft.sql` as a data-modeling exercise. Draw an ER diagram, identify cardinalities, check whether every relationship has a suitable key, and decide which business rules should be represented by constraints. This is a schema draft, not a complete booking system.

## Practice loop

For every exercise: (1) state the question in your own words, (2) predict the result shape, (3) write the query, (4) test on a small result set, (5) compare against the preserved solution, and (6) note one improvement or edge case.
