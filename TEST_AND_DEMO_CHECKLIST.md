# Test checklist — Hekima Library Management System

Do not mark a test as passed until it has been executed on your computer. Record actual result, tester, date and screenshot/notes.

| ID | Test | Expected outcome | Result |
|---|---|---|---|
| T-01 | Create first administrator | Account created without a preset password | Pending |
| T-02 | Valid and invalid logins | Valid user signs in; invalid details are rejected | Pending |
| T-03 | Librarian restrictions | Admin-only pages absent; admin actions reject unauthorized execution | Pending |
| T-04 | Add and edit a book | Details and copy counts saved after restarting | Pending |
| T-05 | Search by title, author, ISBN, category and code | Matching books displayed | Pending |
| T-06 | Register a member and reuse same member ID | First succeeds; duplicate ID rejected | Pending |
| T-07 | Issue one copy | Loan saved; available copies decrease by one | Pending |
| T-08 | Issue when no copies are available | Attempt rejected; no extra loan created | Pending |
| T-09 | Return a book | Return date recorded; available copies increase; loan history retained | Pending |
| T-10 | Attempt to return the same loan twice | Second attempt rejected | Pending |
| T-11 | Overdue list | Active loan with due date before today shown as overdue | Pending |
| T-12 | Default fine policy | Overdue record shown with KES 0/day | Pending |
| T-13 | Fine policy set by admin | Return after due date calculates days × configured rate | Pending |
| T-14 | Catalogue and date-filtered reports | Correct records appear | Pending |
| T-15 | Export CSV | CSV readable in Excel without altering data | Pending |
| T-16 | Create/disable/reset user login | Account controls respond correctly | Pending |
| T-17 | Audit trail | Critical records show user, action and time | Pending |
| T-18 | Backup | `.accdb` copy saved and readable in Access | Pending |
| T-19 | Restore to separate test folder | Restored copy contains matching book/member/loan records | Pending |
| T-20 | Performance | Searches complete within SRS target of 3 seconds on pilot data | Pending |

## Suggested demonstration

1. Sign in as administrator.
2. Show the book catalogue and search for `Database`.
3. Register a fictional member.
4. Issue **one book** with today as issue date and 14 days from now as due date; demonstrate the stock decrease.
5. Return that book and show stock restored.
6. To test overdue immediately **using invented records only**, enter a retrospective issue date (e.g. 7 days ago) and a due date (e.g. 3 days ago). Show the overdue list. An issue date may be in the past for record-entry/migration testing; the due date must still be after the issue date.
7. Generate loan activity and overdue reports, export CSV.
8. Sign in as Librarian and confirm administrative pages are not shown.
9. Return to Admin and show Audit Log; back up the Access file.

### Scope and limitations

- Prototype works against one local Access `.accdb` file, not a central multi-campus database.
- No automatic email/SMS reminders or member login in the current version.
- Fine calculation is optional. No online payments.
- No formal performance, security-penetration or multi-user stress testing has been performed here.
