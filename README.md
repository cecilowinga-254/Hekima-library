# Hekima Institution — Library Management System

**Editable diploma project starter (C# Windows Forms + Microsoft Access)**

Based on the supplied *Design and Development of a Library Management System* proposal and Cecil Library Software Requirements Specification (SRS). The proposal identifies Cecil Davies Makio (25/02651), supervisor Sharon Anyango, and Hekima Institution as the proposed system context.

## 1. What this application contains

- **Sign-in:** first-run administrator setup; salted PBKDF2 passwords; Administrator and Librarian roles.
- **Overview:** titles, available copies, registered members, loans, overdue count and today's returns.
- **Book catalogue:** register/edit books; category, ISBN and copy counts; search by title, author, book ID, category or ISBN.
- **Library members:** register/edit; unique member IDs; deactivate an account with no active loans.
- **Borrow & return:** issue an available book to an active member; record issue and due dates; return and maintain history.
- **Overdue loans:** highlight overdue items; optional fine per day (default **KES 0.00**).
- **Reports:** book availability, members, loan activity, returns, overdue items; date filtering and CSV export.
- **Administration:** create/disable/reset user accounts; optional fine policy; audit trail; Access database backup.

The base version **does not** provide member self-service login, online fine payment, RFID/barcode, e-books, multi-location synchronization or a production network server. Those are outside the initial SRS scope or optional. Do not describe them as implemented.

## 2. Requirements to install on Windows

- Visual Studio 2022 or later with **.NET desktop development** workload.
- .NET 8 SDK and Windows Forms targeting support.
- Microsoft Access (to create the `.accdb` file).
- Microsoft Access Database Engine / ACE OLE DB provider matching the application architecture (project initially targets **x64**).
- Internet access **once** for Visual Studio to restore `System.Data.OleDb` 8.0.0 from NuGet if it is not already cached.

**Important:** Microsoft Access is the database; Visual Studio is where you edit/run the C# Windows Forms application. No XAMPP, MySQL, PHP or browser is required.

## 3. Create the database (do this only once)

1. In File Explorer, create a folder named **HekimaLibrary** under your Windows **Documents** folder.
   - If Documents is synchronized with OneDrive, this may be under `OneDrive\Documents\HekimaLibrary`. The program uses the Windows Documents location automatically.
2. Open **Microsoft Access → Blank Database**.
3. Save it as **HekimaLibrary.accdb** inside that folder.
4. Close `Table1` without saving it.
5. In Access, press **Alt + F11** to open the VBA editor.
6. **Preferred method:** choose **File → Import File**, and select `Database\SetupHekimaLibrary.bas` from this project. This avoids duplicate `Option Compare Database` lines.
   - **Copy-and-paste alternative:** Insert → Module, paste the entire contents of `Database\SetupHekimaLibrary_PASTE_IN_ACCESS.txt`. If Access added its own `Option Compare Database`, keep only one.
7. Press **Ctrl + G** to open the Immediate Window and enter:

   `BuildHekimaLibrary`

8. Press **Enter**. A success message will appear if the tables and sample records were created.
9. Close Microsoft Access completely before starting the Visual Studio application.

**Warning:** Run the setup only on a **new blank** `.accdb`. If it partially fails, create a new blank file rather than rerunning on a half-created schema. It intentionally refuses to rerun after `Books` exists.

## 4. Run in Visual Studio

1. Extract this project ZIP.
2. Open `HekimaLibrarySystem.sln` in Visual Studio.
3. Confirm the **.NET desktop development** workload is installed.
4. Right-click the project → **Restore NuGet Packages** if packages have not restored automatically.
5. Confirm **Build → Platform target** matches your Microsoft Access installation:
   - Access **64-bit** → `x64`
   - Access **32-bit** → `x86`
   To change: right-click the project → Properties → Build → Platform target. The project file initially targets x64.
6. Select **Build → Rebuild Solution**.
7. Press **F5**.
8. On first run, click **Create first administrator** and choose your own username and password.
9. Sign in. The seeded sample book titles and two fictional members should appear.

**Provider not registered?** Match 32-bit/64-bit first. If the ACE OLE DB provider is still unavailable, check Microsoft's Access Database Engine/Access Runtime installation for your Office version. Don't randomly install a conflicting Office bitness.

**File not found?** Check that the filename is exactly `HekimaLibrary.accdb` under the Windows Documents `HekimaLibrary` folder. Don't save the database inside `bin\Debug`.

## 5. Daily use

1. **Catalogue → Add book:** enter a unique book ID, title, author, category, ISBN (optional), total copies.
2. **Members → Register member:** enter a unique member ID, full name and contacts.
3. **Borrow & return → Issue book:** choose a member, a book with available copies, issue date and due date; save.
4. **Overview:** available copy count decreases and active loan count increases.
5. **Borrow & return → Return selected:** select the active loan, choose return date and save.
6. **Overview:** available copies increase. The borrowing history remains accessible.
7. **Overdue loans:** overdue records appear automatically once today's date passes the due date and no return is recorded.
8. **Reports:** choose a report, date range (for loans and returns), Generate, then Export CSV if needed.

**Fines:** under **Fine policy** an administrator may configure KES per overdue day. It starts at KES 0.00, so overdue records are tracked even when the library does not charge fines. The calculated amount is saved when a book is returned. Fines are calculated, **not collected through a payment gateway**.

## 6. Where to edit the project

| You want to change… | File |
|---|---|
| Deep plum, purple, lilac, sage and white palette; buttons and tables | `Forms\Theme.cs` |
| Sidebar, overview, catalogue, loans, reports, user interface actions | `Forms\MainForm.cs` |
| Login and first-run administrator | `Forms\LoginForm.cs` |
| Data entry and pop-up forms | `Forms\EntryDialog.cs` |
| Book availability, borrowing, returns, validation and fine calculation | `Services\LibraryService.cs` |
| Database file path, SQL connections, password hashing, transactions | `Services\Db.cs` |
| Access schema and seed data | `Database\SetupHekimaLibrary.bas` |

To edit a screen, open its `.cs` file in Visual Studio. The forms are created with C# rather than `.Designer.cs`, which keeps the entire interface editable with ordinary copy/paste. Make one small change at a time, save and rebuild.

## 7. Preserving data

The setup script only creates the tables and fictitious sample data. **Never rerun it against your working database.** Editing/rebuilding the source code does not delete a properly stored `.accdb` file. However, always back up your `.accdb` before experimenting with data structure changes.

The Reports screen includes **Back up database** for administrators. Verify the created file, and perform a separate restore test on a copy before claiming recovery capability is fully validated. Backups are not automatic.

For demonstration, avoid real student/member personal information. The starter book titles, names and emails are fictional.

## 8. Academic documentation note

The uploaded SRS left the final language and database open. This starter chooses **C# + Windows Forms + Microsoft Access**, consistent with the previously agreed Simba Hotel approach. Update SRS §§2.7, 4.3 and 7.2 to describe that choice when Cecil finalizes the project documentation. The programme is a local Windows desktop prototype for a small/medium library, not an internet-based institution-wide system.

**Build/testing disclosure:** The source files have been prepared and checked for structural consistency, but this environment does not have Windows, Visual Studio or Microsoft Access to run the real application. Compile and complete the test checklist in your Windows environment before presenting it as tested.
