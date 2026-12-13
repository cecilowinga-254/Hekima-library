# Original SRS → working prototype mapping

Source files supplied: `Library_Management_System_Proposal_Hekima_Institution_Updated.docx` and `Cecil_Library_SRS.docx`.

| SRS feature | Implementation |
|---|---|
| FR-01–04 authentication, role access, account management | First-run admin, Admin/Librarian login, account creation, disable/enable and password reset |
| FR-05–09 catalogue | Add/edit book, unique BookCode, searchable title/author/ISBN/category/code, available copies |
| FR-10–13 members | Register/edit/search, unique MemberCode and active status |
| FR-14–18 loans & returns | Issue, live stock availability check, return date, stock restoration, preserved history |
| FR-19–21 overdue & optional fines | Overdue list and administrator-configured fine per day; default zero |
| FR-22–25 reports | Catalogue, members, loan issue/return by date, overdue, CSV export |
| FR-26–29 validation | Required fields, duplicate IDs, date checks, error messages, persisted Access records; confirmation for user deactivation |
| Non-functional security | Hashed/salted password and role-controlled UI/actions; basic Access desktop prototype security only |
| Performance target <3 seconds | Target only; run actual test before claiming compliance |
| Member-facing catalogue | Optional in SRS; NOT implemented for first version |
| Barcode/RFID, e-books, online payment, external network | Excluded per initial SRS |

Original SRS left language/database unspecified. A supplementary design decision now chooses C# Windows Forms, .NET 8, ADO.NET OleDb and local Microsoft Access `.accdb`; update the formal SRS/software design document accordingly.

The proposal includes an estimated schedule ending 20 Dec 2026. Do not mark its remaining future milestones complete unless Cecil has actually completed them.
