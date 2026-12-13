# Database entities and relationships

The Access setup creates six tables:

- `Books` (BookID PK, BookCode unique, Title, Author, Category, ISBN, TotalCopies, IsActive)
- `Members` (MemberID PK, MemberCode unique, FullName, Phone, Email, RegisteredAt, IsActive)
- `AppUsers` (UserID PK, Username unique, PasswordHash, UserRole, IsActive)
- `Loans` (LoanID PK, BookID FK, MemberID FK, IssueDate, DueDate, ReturnDate nullable, FineAmount, IssuedBy FK, ReturnedBy FK nullable)
- `Settings` (SettingID PK, SettingKey unique, SettingValue)
- `AuditLogs` (AuditID PK, UserID FK, ActionName, EntityName, RecordID, EventAt)

Relationships:

`Books 1 -- many Loans -- many-to-one Members`

`AppUsers 1 -- many Loans (IssuedBy)`

`AppUsers 1 -- many Loans (ReturnedBy, optional)`

`AppUsers 1 -- many AuditLogs`

An active loan has `ReturnDate IS NULL`. Current available copies = `Books.TotalCopies - active loan count`. An overdue loan has `ReturnDate IS NULL` and `DueDate < today`.

Access relationships can be viewed under **Database Tools > Relationships** after running setup. Do not enable cascading deletes for historical loans.
