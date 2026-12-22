# Change Manifest

## Summary

This update converts the uploaded folder collection into a navigable T-SQL practice workbook. The original 10 SQL scripts and Day 5 RAR recording were preserved byte-for-byte; SQL files were reorganized and renamed, not rewritten. A separate syntax-corrected HR DDL reference and learning documentation were added.

## Original SQL files moved/renamed (contents unchanged)

| New path | Original path | Content |
|---|---|---|
| `01-foundations/01-create-hr-tables.sql` | `Day1/Creating Table.sql` | Preserved byte-for-byte |
| `01-foundations/02-insert-and-identity-practice.sql` | `Day1/Try Inserting Data.sql` | Preserved byte-for-byte |
| `01-foundations/03-joins-subqueries-and-aggregates.sql` | `Day1/Join.sql` | Preserved byte-for-byte |
| `01-foundations/04-hr-analytics-quiz-solutions.sql` | `Day1/Quiz.sql` | Preserved byte-for-byte |
| `02-data-migration/01-northwind-to-sales-migration.sql` | `Day2/Migrate.sql` | Preserved byte-for-byte |
| `03-advanced-querying/01-cte-pagination-and-pivot.sql` | `Day3/Day 3.sql` | Preserved byte-for-byte |
| `03-advanced-querying/02-adventureworks-week-1-quiz-solutions.sql` | `Day3/Quiz W1.sql` | Preserved byte-for-byte |
| `04-stored-procedures/01-update-summary-order-cursor-exercise.sql` | `Day4/storedprocedure.sql` | Preserved byte-for-byte |
| `04-stored-procedures/02-create-work-order-routing-exercise.sql` | `Day4/Quiz final W1.sql` | Preserved byte-for-byte |
| `05-mini-project-hotel-booking/01-booking-schema-draft.sql` | `MiniProject/query.sql` | Preserved byte-for-byte |

## Added files

| File | Purpose |
|---|---|
| `README.md` | Project scope, prerequisites, safe usage, navigation |
| `STUDY_PLAN.md` | Suggested learning sequence and practice loop |
| `MATERIALS_MAP.md` | Maps original paths to the new workbook structure |
| `REVIEW_NOTES.md` | Static review of syntax, logic, rerun and safety concerns |
| `reference-solutions/01-create-hr-schema-syntax-fixed.sql` | Separate corrected example for the HR DDL syntax exercise |
| `.gitignore` | Ignores local database files, IDE state, and private session recording |
| `.editorconfig` | Editor defaults for future edits |

## Recording

`private-assets/day-05-zoom-session-recording.rar` is preserved in the ZIP. The entire directory is Git-ignored by default because the recording may contain other meeting participants’ personal information. Review consent before publishing it.

## Verification

- Confirmed ZIP extraction and enumerated all source files.
- Verified SHA-256 equality for all 10 original SQL scripts and the RAR recording.
- Verified the output ZIP after packaging.
- SQL Server execution was not performed; there was no SQL Server instance or sample databases available.

## Important

No license file was included in the uploaded archive; no license was added. The workbook is a study collection, not a production-ready database project.
