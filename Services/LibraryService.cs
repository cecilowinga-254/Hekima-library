using System.Data;
using System.Globalization;

namespace HekimaLibrarySystem.Services;

// Contains the business rules independently of the Windows Forms controls.
public static class LibraryService
{
    public static DataTable Books(string search = "")
    {
        var result = Db.Query("SELECT [BookID],[BookCode],[Title],[Author],[Category],[ISBN],[TotalCopies] " +
            "FROM [Books] WHERE [IsActive]=True ORDER BY [Title]");
        result.Columns.Add("AvailableCopies", typeof(int));
        foreach (DataRow row in result.Rows)
        {
            int id = Convert.ToInt32(row["BookID"]);
            int issued = Db.Count("SELECT COUNT(*) FROM [Loans] WHERE [BookID]=? AND [ReturnDate] IS NULL", id);
            row["AvailableCopies"] = Convert.ToInt32(row["TotalCopies"]) - issued;
        }
        if (string.IsNullOrWhiteSpace(search)) return result;
        var filtered = result.Clone();
        foreach (DataRow row in result.Rows)
        {
            if (new[] { "BookID", "BookCode", "Title", "Author", "Category", "ISBN" }
                .Any(key => Convert.ToString(row[key])?.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase) == true))
                filtered.ImportRow(row);
        }
        return filtered;
    }

    public static DataTable Members(string search = "")
    {
        var data = Db.Query("SELECT [MemberID],[MemberCode],[FullName],[Phone],[Email],[RegisteredAt],[IsActive] " +
            "FROM [Members] ORDER BY [FullName]");
        if (string.IsNullOrWhiteSpace(search)) return data;
        var filtered = data.Clone();
        foreach (DataRow row in data.Rows)
            if (new[] { "MemberCode", "FullName", "Phone", "Email" }.Any(k =>
                Convert.ToString(row[k])?.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase) == true))
                filtered.ImportRow(row);
        return filtered;
    }

    public static DataTable Loans()
    {
        var data = Db.Query("SELECT l.[LoanID],m.[MemberCode],m.[FullName] AS [Member]," +
            "b.[BookCode],b.[Title] AS [Book],l.[IssueDate],l.[DueDate],l.[ReturnDate],l.[FineAmount] " +
            "FROM ([Loans] AS l INNER JOIN [Members] AS m ON l.[MemberID]=m.[MemberID]) " +
            "INNER JOIN [Books] AS b ON l.[BookID]=b.[BookID] ORDER BY l.[LoanID] DESC");
        data.Columns.Add("Status", typeof(string));
        data.Columns.Add("DaysOverdue", typeof(int));
        foreach (DataRow row in data.Rows)
        {
            bool returned = row["ReturnDate"] is not DBNull;
            DateTime due = Convert.ToDateTime(row["DueDate"]).Date;
            DateTime end = returned ? Convert.ToDateTime(row["ReturnDate"]).Date : DateTime.Today;
            int days = Math.Max(0, (end - due).Days);
            row["Status"] = returned ? "Returned" : days > 0 ? "Overdue" : "Issued";
            row["DaysOverdue"] = days;
        }
        return data;
    }

    public static DataTable OverdueLoans()
    {
        DataTable loans = Loans();
        var result = loans.Clone();
        result.Columns.Add("EstimatedFineKES", typeof(decimal));
        decimal finePerDay = Db.FinePerDay();
        foreach (DataRow row in loans.Rows)
        {
            if (Convert.ToString(row["Status"]) != "Overdue") continue;
            var appended = result.NewRow();
            foreach (DataColumn column in loans.Columns) appended[column.ColumnName] = row[column.ColumnName];
            appended["EstimatedFineKES"] = Convert.ToInt32(row["DaysOverdue"]) * finePerDay;
            result.Rows.Add(appended);
        }
        return result;
    }

    public static DataTable Users() => Db.Query(
        "SELECT [UserID],[Username],[UserRole],[IsActive] FROM [AppUsers] ORDER BY [UserID]");

    public static DataTable Audit() => Db.Query(
        "SELECT a.[AuditID],u.[Username],a.[ActionName],a.[EntityName],a.[RecordID],a.[EventAt] " +
        "FROM [AuditLogs] AS a INNER JOIN [AppUsers] AS u ON a.[UserID]=u.[UserID] " +
        "ORDER BY a.[AuditID] DESC");

    public static int AddBook(string code, string title, string author, string category,
        string isbn, int total, int actor)
    {
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(title) ||
            string.IsNullOrWhiteSpace(author) || string.IsNullOrWhiteSpace(category))
            throw new InvalidOperationException("Book code, title, author and category are required.");
        if (total < 1) throw new InvalidOperationException("A book needs at least one copy.");
        if (Db.Count("SELECT COUNT(*) FROM [Books] WHERE [BookCode]=?", code.Trim()) > 0)
            throw new InvalidOperationException("This book code is already registered.");
        int id = Db.Insert("INSERT INTO [Books] ([BookCode],[Title],[Author],[Category],[ISBN],[TotalCopies],[IsActive]) " +
            "VALUES (?,?,?,?,?,?,?)", code.Trim(), title.Trim(), author.Trim(), category.Trim(),
            isbn.Trim(), total, true);
        Db.Audit(actor, "Add", "Books", id);
        return id;
    }

    public static void EditBook(int id, string code, string title, string author, string category,
        string isbn, int total, int actor)
    {
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(title) ||
            string.IsNullOrWhiteSpace(author) || string.IsNullOrWhiteSpace(category))
            throw new InvalidOperationException("Book code, title, author and category are required.");
        if (Db.Count("SELECT COUNT(*) FROM [Books] WHERE [BookCode]=? AND [BookID]<>?", code.Trim(), id) > 0)
            throw new InvalidOperationException("Another book already uses that code.");
        int activeLoans = Db.Count("SELECT COUNT(*) FROM [Loans] WHERE [BookID]=? AND [ReturnDate] IS NULL", id);
        if (total < 1 || total < activeLoans)
            throw new InvalidOperationException($"Total copies must be at least {Math.Max(1, activeLoans)} because copies are currently loaned out.");
        Db.Execute("UPDATE [Books] SET [BookCode]=?,[Title]=?,[Author]=?,[Category]=?,[ISBN]=?,[TotalCopies]=? WHERE [BookID]=?",
            code.Trim(), title.Trim(), author.Trim(), category.Trim(), isbn.Trim(), total, id);
        Db.Audit(actor, "Edit", "Books", id);
    }

    public static int AddMember(string code, string name, string phone, string email, int actor)
    {
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("Member ID and full name are required.");
        if (Db.Count("SELECT COUNT(*) FROM [Members] WHERE [MemberCode]=?", code.Trim()) > 0)
            throw new InvalidOperationException("This member ID is already registered.");
        int id = Db.Insert("INSERT INTO [Members] ([MemberCode],[FullName],[Phone],[Email],[RegisteredAt],[IsActive]) " +
            "VALUES (?,?,?,?,?,?)", code.Trim(), name.Trim(), phone.Trim(), email.Trim(), DateTime.Now, true);
        Db.Audit(actor, "Register", "Members", id);
        return id;
    }

    public static void EditMember(int id, string code, string name, string phone,
        string email, bool active, int actor)
    {
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("Member ID and full name are required.");
        if (Db.Count("SELECT COUNT(*) FROM [Members] WHERE [MemberCode]=? AND [MemberID]<>?", code.Trim(), id) > 0)
            throw new InvalidOperationException("Another member already uses that ID.");
        if (!active && Db.Count("SELECT COUNT(*) FROM [Loans] WHERE [MemberID]=? AND [ReturnDate] IS NULL", id) > 0)
            throw new InvalidOperationException("Return the member's outstanding books before deactivating the account.");
        Db.Execute("UPDATE [Members] SET [MemberCode]=?,[FullName]=?,[Phone]=?,[Email]=?,[IsActive]=? WHERE [MemberID]=?",
            code.Trim(), name.Trim(), phone.Trim(), email.Trim(), active, id);
        Db.Audit(actor, "Edit", "Members", id);
    }

    // Atomic availability check + insertion. For a local student database; a shared server
    // would need a separate concurrency design before multiple branches could use it.
    public static int IssueBook(int bookId, int memberId, DateTime issued, DateTime due, int actor)
    {
        issued = issued.Date;
        due = due.Date;
        if (issued > DateTime.Today)
            throw new InvalidOperationException("The issue date cannot be in the future.");
        if (due <= issued)
            throw new InvalidOperationException("The due date must be later than the issue date.");
        return Db.WithTransaction((conn, tx) =>
        {
            object? copies = Db.TxScalar(conn, tx,
                "SELECT [TotalCopies] FROM [Books] WHERE [BookID]=? AND [IsActive]=True", bookId);
            if (copies == null) throw new InvalidOperationException("Book not available in the catalogue.");
            object? member = Db.TxScalar(conn, tx,
                "SELECT [MemberID] FROM [Members] WHERE [MemberID]=? AND [IsActive]=True", memberId);
            if (member == null) throw new InvalidOperationException("Member account is not active.");
            int current = Convert.ToInt32(Db.TxScalar(conn, tx,
                "SELECT COUNT(*) FROM [Loans] WHERE [BookID]=? AND [ReturnDate] IS NULL", bookId) ?? 0);
            if (current >= Convert.ToInt32(copies))
                throw new InvalidOperationException("All copies are currently issued. Choose another book.");
            int loanId = Db.TxInsert(conn, tx,
                "INSERT INTO [Loans] ([BookID],[MemberID],[IssueDate],[DueDate],[ReturnDate],[FineAmount],[IssuedBy]) " +
                "VALUES (?,?,?,?,?,?,?)", bookId, memberId, issued, due, null, 0m, actor);
            Db.TxAudit(conn, tx, actor, "Issue", "Loans", loanId);
            return loanId;
        });
    }

    public static decimal ReturnBook(int loanId, DateTime returnDate, int actor)
    {
        returnDate = returnDate.Date;
        if (returnDate > DateTime.Today)
            throw new InvalidOperationException("The return date cannot be in the future.");
        decimal configuredFine = Db.FinePerDay();
        return Db.WithTransaction((conn, tx) =>
        {
            // Read dates in the same transaction before changing the loan.
            object? issueObj = Db.TxScalar(conn, tx,
                "SELECT [IssueDate] FROM [Loans] WHERE [LoanID]=? AND [ReturnDate] IS NULL", loanId);
            object? dueObj = Db.TxScalar(conn, tx,
                "SELECT [DueDate] FROM [Loans] WHERE [LoanID]=? AND [ReturnDate] IS NULL", loanId);
            if (issueObj == null || dueObj == null)
                throw new InvalidOperationException("This loan is already returned or cannot be found.");
            DateTime issued = Convert.ToDateTime(issueObj).Date;
            DateTime due = Convert.ToDateTime(dueObj).Date;
            if (returnDate < issued)
                throw new InvalidOperationException("Return date cannot be earlier than the issue date.");
            decimal fine = Math.Max(0, (returnDate - due).Days) * configuredFine;
            int affected = Db.TxExecute(conn, tx,
                "UPDATE [Loans] SET [ReturnDate]=?,[FineAmount]=?,[ReturnedBy]=? " +
                "WHERE [LoanID]=? AND [ReturnDate] IS NULL", returnDate, fine, actor, loanId);
            if (affected != 1) throw new InvalidOperationException("Unable to update this loan.");
            Db.TxAudit(conn, tx, actor, "Return", "Loans", loanId);
            return fine;
        });
    }

    public static void AddUser(string name, string password, string role, LoggedInUser actor)
    {
        if (!actor.IsAdmin) throw new UnauthorizedAccessException("Administrator permissions required.");
        if (string.IsNullOrWhiteSpace(name) || password.Length < 8)
            throw new InvalidOperationException("Enter a username and a password of at least 8 characters.");
        if (role != "Administrator" && role != "Librarian")
            throw new InvalidOperationException("Select Administrator or Librarian.");
        if (Db.Count("SELECT COUNT(*) FROM [AppUsers] WHERE [Username]=?", name.Trim()) > 0)
            throw new InvalidOperationException("Username already exists.");
        int id = Db.Insert("INSERT INTO [AppUsers] ([Username],[PasswordHash],[UserRole],[IsActive]) VALUES (?,?,?,?)",
            name.Trim(), Db.HashPassword(password), role, true);
        Db.Audit(actor.Id, "CreateUser", "AppUsers", id);
    }

    public static void ResetPassword(int userId, string password, LoggedInUser actor)
    {
        if (!actor.IsAdmin) throw new UnauthorizedAccessException("Administrator permissions required.");
        if (password.Length < 8) throw new InvalidOperationException("Password must contain at least 8 characters.");
        if (Db.Execute("UPDATE [AppUsers] SET [PasswordHash]=? WHERE [UserID]=?",
                Db.HashPassword(password), userId) != 1)
            throw new InvalidOperationException("User not found.");
        Db.Audit(actor.Id, "ResetPassword", "AppUsers", userId);
    }

    public static void SetUserActive(int id, bool active, LoggedInUser actor)
    {
        if (!actor.IsAdmin) throw new UnauthorizedAccessException("Administrator permissions required.");
        if (actor.Id == id && !active)
            throw new InvalidOperationException("You cannot disable your own account.");
        Db.Execute("UPDATE [AppUsers] SET [IsActive]=? WHERE [UserID]=?", active, id);
        Db.Audit(actor.Id, active ? "EnableUser" : "DisableUser", "AppUsers", id);
    }

    public static void ChangeFinePolicy(decimal fine, LoggedInUser actor)
    {
        if (!actor.IsAdmin) throw new UnauthorizedAccessException("Administrator permissions required.");
        if (fine < 0 || fine > 10000) throw new InvalidOperationException("Fine per day must be between 0 and KES 10,000.");
        string value = fine.ToString("0.00", CultureInfo.InvariantCulture);
        Db.Execute("UPDATE [Settings] SET [SettingValue]=? WHERE [SettingKey]='FinePerDay'", value);
        Db.Audit(actor.Id, "ChangeFinePolicy", "Settings", 1);
    }

    public static DataTable Report(string reportType, DateTime from, DateTime through)
    {
        if (from.Date > through.Date) throw new InvalidOperationException("The start date cannot be after the end date.");
        if (reportType == "Books & availability") return Books();
        if (reportType == "Members") return Members();
        if (reportType == "Overdue loans") return OverdueLoans();
        var all = Loans();
        var filtered = all.Clone();
        foreach (DataRow row in all.Rows)
        {
            if (reportType == "Returns" && row["ReturnDate"] is DBNull) continue;
            DateTime date = reportType == "Returns"
                ? Convert.ToDateTime(row["ReturnDate"]).Date
                : Convert.ToDateTime(row["IssueDate"]).Date;
            if (date >= from.Date && date <= through.Date) filtered.ImportRow(row);
        }
        return filtered;
    }
}
