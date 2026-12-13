using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using HekimaLibrarySystem.Services;

namespace HekimaLibrarySystem.Forms;

public sealed class MainForm : Form
{
    private readonly LoggedInUser _user;
    private readonly Panel _content = new() { Dock = DockStyle.Fill, BackColor = Theme.Background };
    private readonly Dictionary<string, Button> _menu = new();
    private string _page = "Overview";

    public MainForm(LoggedInUser user)
    {
        _user = user;
        Text = "Hekima Institution | Library Management System";
        MinimumSize = new Size(1050, 690);
        WindowState = FormWindowState.Maximized;
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Font;
        Font = Theme.Font();
        BackColor = Theme.Background;

        var header = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Theme.White };
        var headerName = Theme.Label("Library administration", 14, true);
        headerName.Location = new Point(31, 22);
        header.Controls.Add(headerName);
        var logout = Theme.Button("Sign out", false, 95);
        logout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        logout.Click += (_, _) => Close();
        header.Controls.Add(logout);
        var who = Theme.Label($"{_user.Username}  ·  {_user.Role}", 9, true);
        who.ForeColor = Theme.Purple;
        who.AutoSize = true;
        header.Controls.Add(who);
        header.Resize += (_, _) =>
        {
            logout.Location = new Point(header.ClientSize.Width - 112, 17);
            who.Location = new Point(Math.Max(250, logout.Left - who.PreferredWidth - 18), 27);
        };

        var sidebar = new TableLayoutPanel
        {
            Dock = DockStyle.Left, Width = 247, BackColor = Theme.Plum,
            RowCount = 3, ColumnCount = 1, Padding = new Padding(0)
        };
        sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 137));
        sidebar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        sidebar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        sidebar.Controls.Add(Theme.Brand(), 0, 0);
        var bottom = new Label
        {
            Text = "HEKIMA LIBRARY  |  DIPLOMA PROJECT", Dock = DockStyle.Fill,
            ForeColor = Theme.Lilac, Font = Theme.Font(8), TextAlign = ContentAlignment.MiddleCenter
        };
        sidebar.Controls.Add(bottom, 0, 2);
        var nav = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, AutoScroll = true, BackColor = Theme.Plum,
            Padding = new Padding(11, 5, 8, 10)
        };
        sidebar.Controls.Add(nav, 0, 1);
        AddNav(nav, "Overview", "Overview", ShowOverview);
        AddGroup(nav, "LIBRARY OPERATIONS");
        AddNav(nav, "Books", "Book catalogue", ShowBooks);
        AddNav(nav, "Members", "Library members", ShowMembers);
        AddNav(nav, "Loans", "Borrow & return", ShowLoans);
        AddNav(nav, "Overdue", "Overdue loans", ShowOverdue);
        AddNav(nav, "Reports", "Reports", ShowReports);
        if (user.IsAdmin)
        {
            AddGroup(nav, "ADMINISTRATION");
            AddNav(nav, "Users", "User accounts", ShowUsers);
            AddNav(nav, "Settings", "Fine policy", ShowSettings);
            AddNav(nav, "Audit", "Audit log", ShowAudit);
        }
        var right = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1,
            BackColor = Theme.Background
        };
        right.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        right.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        right.Controls.Add(header, 0, 0);
        right.Controls.Add(_content, 0, 1);
        var shell = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, RowCount = 1, ColumnCount = 2,
            Margin = new Padding(0), Padding = new Padding(0)
        };
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 247));
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        shell.Controls.Add(sidebar, 0, 0);
        shell.Controls.Add(right, 1, 0);
        Controls.Add(shell);
        ShowOverview();
    }

    private void AddGroup(FlowLayoutPanel menu, string text)
    {
        menu.Controls.Add(new Label
        {
            Text = text, Width = 215, Height = 39,
            Padding = new Padding(7, 17, 0, 0),
            ForeColor = Theme.Lilac, Font = Theme.Font(8, FontStyle.Bold)
        });
    }

    private void AddNav(FlowLayoutPanel nav, string key, string text, Action action)
    {
        var button = new Button
        {
            Text = text, Tag = key, Width = 211, Height = 39,
            UseMnemonic = false, TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(14, 0, 0, 0), Margin = new Padding(0, 0, 0, 3),
            FlatStyle = FlatStyle.Flat, BackColor = Theme.Plum,
            ForeColor = Theme.White, Font = Theme.Font(10), Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) => action();
        nav.Controls.Add(button);
        _menu[key] = button;
    }

    private void Activate(string key)
    {
        _page = key;
        foreach (var pair in _menu)
        {
            bool current = pair.Key == key;
            pair.Value.BackColor = current ? Theme.White : Theme.Plum;
            pair.Value.ForeColor = current ? Theme.Plum : Theme.White;
            pair.Value.Font = Theme.Font(10, current ? FontStyle.Bold : FontStyle.Regular);
        }
    }

    private void Present(Control page)
    {
        _content.Controls.Clear();
        page.Dock = DockStyle.Fill;
        _content.Controls.Add(page);
    }

    private TableLayoutPanel Page(string title, string subtitle, FlowLayoutPanel buttons,
        Control contents, string? footer = null)
    {
        var page = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, BackColor = Theme.Background, Padding = new Padding(25, 20, 25, 22),
            RowCount = 4, ColumnCount = 1
        };
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 89));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        var heading = new Panel { Dock = DockStyle.Fill };
        var main = Theme.Label(title, 20, true);
        main.Location = new Point(5, 6);
        heading.Controls.Add(main);
        var desc = Theme.Label(subtitle, 10);
        desc.ForeColor = Theme.Muted;
        desc.Location = new Point(6, 48);
        heading.Controls.Add(desc);
        page.Controls.Add(heading, 0, 0);
        buttons.Dock = DockStyle.Fill;
        buttons.FlowDirection = FlowDirection.LeftToRight;
        buttons.WrapContents = false;
        buttons.AutoScroll = true;
        buttons.Padding = new Padding(5, 3, 0, 4);
        buttons.BackColor = Theme.White;
        page.Controls.Add(buttons, 0, 1);
        var panel = new Panel
        {
            Dock = DockStyle.Fill, BackColor = Theme.White,
            Padding = new Padding(5, 4, 5, 0)
        };
        contents.Dock = DockStyle.Fill;
        panel.Controls.Add(contents);
        page.Controls.Add(panel, 0, 2);
        var info = Theme.Label(footer ?? "Select a row to view or edit. Changes are saved to Microsoft Access.", 9);
        info.ForeColor = Theme.Muted;
        info.Dock = DockStyle.Fill;
        page.Controls.Add(info, 0, 3);
        return page;
    }

    private static FlowLayoutPanel Actions() => new() { Height = 45, BackColor = Theme.White };

    private static Button ActionButton(FlowLayoutPanel panel, string text, Action action,
        bool primary = false, int width = 146)
    {
        Button b = Theme.Button(text, primary, width);
        b.Click += (_, _) => action();
        panel.Controls.Add(b);
        return b;
    }

    private static int PickedId(DataGridView grid, string key)
    {
        if (grid.SelectedRows.Count == 0 || grid.CurrentRow == null)
            throw new InvalidOperationException("Select a row first.");
        return Convert.ToInt32(grid.CurrentRow.Cells[key].Value);
    }

    private void ExecuteSafely(Action action)
    {
        try { action(); }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Action could not be completed",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static DataGridView Bound(DataTable source,
        params (string Key, string Header)[] headings)
    {
        var grid = Theme.Grid();
        grid.DataSource = source;
        Theme.PrettyColumns(grid, headings);
        return grid;
    }

    private static Panel Stat(string caption, string value, string hint)
    {
        var box = new Panel
        {
            Dock = DockStyle.Fill, BackColor = Theme.White,
            Margin = new Padding(4), Padding = new Padding(18, 10, 10, 10)
        };
        var label = Theme.Label(caption.ToUpperInvariant(), 9, true);
        label.ForeColor = Theme.Muted;
        label.Location = new Point(17, 14);
        box.Controls.Add(label);
        var amount = Theme.Label(value, 22, true);
        amount.Location = new Point(15, 45);
        box.Controls.Add(amount);
        var detail = Theme.Label(hint, 9);
        detail.ForeColor = Theme.Muted;
        detail.Location = new Point(16, 98);
        box.Controls.Add(detail);
        box.Paint += (_, e) =>
        {
            using var brush = new SolidBrush(Theme.Purple);
            e.Graphics.FillRectangle(brush, 0, 0, 4, box.Height);
            using var pen = new Pen(Theme.Border);
            e.Graphics.DrawRectangle(pen, 0, 0, box.Width - 1, box.Height - 1);
        };
        return box;
    }

    private void ShowOverview()
    {
        Activate("Overview");
        int titles = Db.Count("SELECT COUNT(*) FROM [Books] WHERE [IsActive]=True");
        int totalCopies = Convert.ToInt32(Db.Scalar("SELECT SUM([TotalCopies]) FROM [Books] WHERE [IsActive]=True") ?? 0);
        int checkedOut = Db.Count("SELECT COUNT(*) FROM [Loans] WHERE [ReturnDate] IS NULL");
        int members = Db.Count("SELECT COUNT(*) FROM [Members] WHERE [IsActive]=True");
        int late = Db.Count("SELECT COUNT(*) FROM [Loans] WHERE [ReturnDate] IS NULL AND [DueDate]<?", DateTime.Today);
        int returns = Db.Count("SELECT COUNT(*) FROM [Loans] WHERE [ReturnDate]>=? AND [ReturnDate]<?",
            DateTime.Today, DateTime.Today.AddDays(1));
        var toolbar = Actions();
        ActionButton(toolbar, "+ Issue a book", () => ShowLoans(), true, 140);
        ActionButton(toolbar, "Find a book", ShowBooks);
        var content = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 3,
            BackColor = Theme.Background, Padding = new Padding(0, 3, 0, 0)
        };
        for (int i = 0; i < 3; i++) content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, 153));
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, 153));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        content.Controls.Add(Stat("Book titles", titles.ToString(), "Catalogue entries"), 0, 0);
        content.Controls.Add(Stat("Available copies", (totalCopies - checkedOut).ToString(), "Ready to issue"), 1, 0);
        content.Controls.Add(Stat("Active members", members.ToString(), "Registered readers"), 2, 0);
        content.Controls.Add(Stat("Books on loan", checkedOut.ToString(), "Currently borrowed"), 0, 1);
        content.Controls.Add(Stat("Overdue loans", late.ToString(), "Requires follow-up"), 1, 1);
        content.Controls.Add(Stat("Returned today", returns.ToString(), "Processed returns"), 2, 1);
        var workflow = new Panel { Dock = DockStyle.Fill, BackColor = Theme.White, Margin = new Padding(4) };
        var how = Theme.Label("Daily library workflow", 13, true);
        how.Location = new Point(22, 19);
        workflow.Controls.Add(how);
        var steps = Theme.Label("01   Register a member\n\n02   Search the book catalogue\n\n03   Issue an available book\n\n04   Record the return\n\n05   Review overdue loans and reports", 10);
        steps.Location = new Point(25, 61);
        workflow.Controls.Add(steps);
        content.Controls.Add(workflow, 0, 2);
        content.SetColumnSpan(workflow, 3);
        Present(Page("Overview", "Books, readers and loan activity at a glance.",
            toolbar, content, "Hekima Institution  ·  Local demonstration database"));
    }

    private void ShowBooks()
    {
        Activate("Books");
        var tools = Actions();
        var search = new TextBox { Width = 255, Font = Theme.Font(10), Margin = new Padding(7, 5, 11, 0) };
        var grid = Bound(LibraryService.Books(),
            ("BookID", "#"), ("BookCode", "Book ID"), ("Title", "Title"),
            ("Author", "Author"), ("Category", "Category"), ("ISBN", "ISBN"),
            ("TotalCopies", "Total"), ("AvailableCopies", "Available"));
        ActionButton(tools, "+ Add book", () => ExecuteSafely(() => BookEditor(null)), true, 125);
        ActionButton(tools, "Edit selected", () => ExecuteSafely(() => BookEditor(PickedId(grid, "BookID"))), false, 126);
        ActionButton(tools, "Refresh", ShowBooks, false, 90);
        tools.Controls.Add(search);
        search.PlaceholderText = "Search title, author, ISBN, category...";
        search.TextChanged += (_, _) => ExecuteSafely(() =>
        {
            grid.DataSource = LibraryService.Books(search.Text);
            Theme.PrettyColumns(grid, ("BookCode", "Book ID"), ("AvailableCopies", "Available"));
        });
        Present(Page("Book catalogue", "Add books, manage copy counts and search the collection.",
            tools, grid));
    }

    private void BookEditor(int? id)
    {
        DataRow? original = id.HasValue
            ? Db.Query("SELECT * FROM [Books] WHERE [BookID]=?", id.Value).Rows.Cast<DataRow>().FirstOrDefault()
            : null;
        using var form = new EntryDialog(id.HasValue ? "Edit book" : "Register book");
        string Val(string column) => original == null ? "" : Convert.ToString(original[column]) ?? "";
        form.AddText("code", "Book ID / code", Val("BookCode"));
        form.AddText("title", "Book title", Val("Title"));
        form.AddText("author", "Author", Val("Author"));
        form.AddText("category", "Category", Val("Category"));
        form.AddText("isbn", "ISBN (optional)", Val("ISBN"));
        form.AddNumber("copies", "Total copies", original == null ? 1 : Convert.ToInt32(original["TotalCopies"]), 1, 50000);
        if (form.ShowDialog(this) != DialogResult.OK) return;
        if (id.HasValue)
            LibraryService.EditBook(id.Value, form.TextValue("code"), form.TextValue("title"),
                form.TextValue("author"), form.TextValue("category"), form.TextValue("isbn"),
                form.IntValue("copies"), _user.Id);
        else
            LibraryService.AddBook(form.TextValue("code"), form.TextValue("title"),
                form.TextValue("author"), form.TextValue("category"), form.TextValue("isbn"),
                form.IntValue("copies"), _user.Id);
        ShowBooks();
    }

    private void ShowMembers()
    {
        Activate("Members");
        var tools = Actions();
        var search = new TextBox { Width = 230, Font = Theme.Font(10), Margin = new Padding(6, 5, 0, 0), PlaceholderText = "Find a member..." };
        var grid = Bound(LibraryService.Members(),
            ("MemberID", "#"), ("MemberCode", "Member ID"), ("FullName", "Full name"),
            ("Phone", "Phone"), ("Email", "Email"), ("RegisteredAt", "Registered"), ("IsActive", "Active"));
        ActionButton(tools, "+ Register member", () => ExecuteSafely(() => MemberEditor(null)), true, 170);
        ActionButton(tools, "Edit member", () => ExecuteSafely(() => MemberEditor(PickedId(grid, "MemberID"))));
        tools.Controls.Add(search);
        search.TextChanged += (_, _) => ExecuteSafely(() =>
        {
            grid.DataSource = LibraryService.Members(search.Text);
            Theme.PrettyColumns(grid, ("MemberCode", "Member ID"), ("FullName", "Full name"));
        });
        Present(Page("Library members", "Register readers and update contact information or active status.", tools, grid));
    }

    private void MemberEditor(int? id)
    {
        DataRow? original = id.HasValue
            ? Db.Query("SELECT * FROM [Members] WHERE [MemberID]=?", id.Value).Rows.Cast<DataRow>().FirstOrDefault()
            : null;
        string Val(string key) => original == null ? "" : Convert.ToString(original[key]) ?? "";
        using var dialog = new EntryDialog(id.HasValue ? "Edit member" : "Register member");
        dialog.AddText("code", "Member ID", Val("MemberCode"));
        dialog.AddText("name", "Full name", Val("FullName"));
        dialog.AddText("phone", "Phone", Val("Phone"));
        dialog.AddText("email", "Email", Val("Email"));
        if (id.HasValue) dialog.AddCheck("active", "Member status", Convert.ToBoolean(original!["IsActive"]));
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        if (id.HasValue && original != null && Convert.ToBoolean(original["IsActive"]) &&
            !dialog.CheckValue("active") &&
            MessageBox.Show(this, "Deactivate this member? They will no longer be able to borrow books.",
                "Confirm deactivation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        if (id.HasValue)
            LibraryService.EditMember(id.Value, dialog.TextValue("code"), dialog.TextValue("name"),
                dialog.TextValue("phone"), dialog.TextValue("email"), dialog.CheckValue("active"), _user.Id);
        else
            LibraryService.AddMember(dialog.TextValue("code"), dialog.TextValue("name"),
                dialog.TextValue("phone"), dialog.TextValue("email"), _user.Id);
        ShowMembers();
    }

    private void ShowLoans()
    {
        Activate("Loans");
        var tools = Actions();
        var grid = Bound(LibraryService.Loans(),
            ("LoanID", "Loan #"), ("MemberCode", "Member ID"), ("Member", "Member"),
            ("BookCode", "Book ID"), ("Book", "Book"), ("IssueDate", "Issued on"),
            ("DueDate", "Due on"), ("ReturnDate", "Returned"),
            ("FineAmount", "Fine (KES)"), ("DaysOverdue", "Late days"));
        ActionButton(tools, "+ Issue book", () => ExecuteSafely(IssueEditor), true);
        ActionButton(tools, "Return selected", () => ExecuteSafely(() => ReturnEditor(PickedId(grid, "LoanID"))), false, 156);
        ActionButton(tools, "Refresh", ShowLoans, false, 90);
        Present(Page("Borrowing & returns", "Record each book issue and return. Past transactions remain in history.",
            tools, grid));
    }

    private void IssueEditor()
    {
        var books = LibraryService.Books().Rows.Cast<DataRow>()
            .Where(r => Convert.ToInt32(r["AvailableCopies"]) > 0)
            .Select(r => (Convert.ToInt32(r["BookID"]),
                $"{r["BookCode"]} - {r["Title"]} ({r["AvailableCopies"]} available)"))
            .ToArray();
        var members = LibraryService.Members().Rows.Cast<DataRow>()
            .Where(r => Convert.ToBoolean(r["IsActive"]))
            .Select(r => (Convert.ToInt32(r["MemberID"]), $"{r["MemberCode"]} - {r["FullName"]}"))
            .ToArray();
        if (books.Length == 0) throw new InvalidOperationException("No available book copies. Add books or return an existing loan first.");
        if (members.Length == 0) throw new InvalidOperationException("No active library members. Register one first.");
        using var dialog = new EntryDialog("Issue a book");
        dialog.AddChoice("book", "Book", books);
        dialog.AddChoice("member", "Member", members);
        dialog.AddDate("issued", "Issue date", DateTime.Today);
        dialog.AddDate("due", "Due date", DateTime.Today.AddDays(14));
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        int loan = LibraryService.IssueBook(dialog.IdValue("book"), dialog.IdValue("member"),
            dialog.DateValue("issued"), dialog.DateValue("due"), _user.Id);
        MessageBox.Show(this, $"Loan #{loan} recorded. Book availability has been updated.", "Book issued");
        ShowLoans();
    }

    private void ReturnEditor(int id)
    {
        var loan = LibraryService.Loans().Rows.Cast<DataRow>()
            .FirstOrDefault(r => Convert.ToInt32(r["LoanID"]) == id);
        if (loan == null || loan["ReturnDate"] is not DBNull)
            throw new InvalidOperationException("Select an active loan that has not been returned.");
        using var dialog = new EntryDialog($"Return loan #{id}");
        dialog.AddDate("date", "Return date", DateTime.Today);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        decimal fine = LibraryService.ReturnBook(id, dialog.DateValue("date"), _user.Id);
        MessageBox.Show(this,
            fine > 0 ? $"Return saved. Fine calculated: KES {fine:N2}." : "Return saved. Book availability has been restored.",
            "Book returned");
        ShowLoans();
    }

    private void ShowOverdue()
    {
        Activate("Overdue");
        var tools = Actions();
        var grid = Bound(LibraryService.OverdueLoans(),
            ("LoanID", "Loan #"), ("MemberCode", "Member ID"), ("Member", "Borrower"),
            ("Book", "Book title"), ("DueDate", "Due date"),
            ("DaysOverdue", "Days overdue"), ("EstimatedFineKES", "Estimated fine (KES)"));
        ActionButton(tools, "Refresh", ShowOverdue, true, 105);
        ActionButton(tools, "Return a book", ShowLoans);
        Present(Page("Overdue loans", "Outstanding books past their due date. Fines are optional and policy-based.",
            tools, grid, "A fine of KES 0.00/day means monitoring is enabled without monetary penalties."));
    }

    private void ShowReports()
    {
        Activate("Reports");
        var tools = Actions();
        string[] types = { "Books & availability", "Members", "Loan activity", "Returns", "Overdue loans" };
        var type = new ComboBox { Width = 185, DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.Font(9), Margin = new Padding(7, 6, 7, 0) };
        type.Items.AddRange(types);
        type.SelectedIndex = 2;
        var from = new DateTimePicker { Width = 119, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-1), Margin = new Padding(2, 7, 8, 0) };
        var through = new DateTimePicker { Width = 119, Format = DateTimePickerFormat.Short, Value = DateTime.Today, Margin = new Padding(2, 7, 8, 0) };
        var grid = Theme.Grid();
        DataTable current = new();
        void Refresh()
        {
            current = LibraryService.Report(Convert.ToString(type.SelectedItem) ?? "Loan activity", from.Value, through.Value);
            grid.DataSource = current;
            Theme.PrettyColumns(grid,
                ("BookID", "#"), ("BookCode", "Book ID"), ("AvailableCopies", "Available"),
                ("MemberCode", "Member ID"), ("IssueDate", "Issued on"),
                ("DueDate", "Due on"), ("ReturnDate", "Returned"),
                ("DaysOverdue", "Days overdue"), ("EstimatedFineKES", "Fine (KES)"));
        }
        tools.Controls.Add(type);
        tools.Controls.Add(from);
        tools.Controls.Add(through);
        ActionButton(tools, "Generate", () => ExecuteSafely(Refresh), true, 95);
        ActionButton(tools, "Export CSV", () => ExecuteSafely(() => Export(current)), false, 105);
        if (_user.IsAdmin)
            ActionButton(tools, "Back up database", () => ExecuteSafely(Backup), false, 154);
        Present(Page("Library reports", "Catalogue, registered members, loans, returns and overdue records.",
            tools, grid, "Date filters apply to issue dates or return dates. Catalogue and overdue reports show current records."));
        ExecuteSafely(Refresh);
    }

    private void Export(DataTable table)
    {
        if (table.Columns.Count == 0) throw new InvalidOperationException("Generate a report first.");
        using var save = new SaveFileDialog
        {
            Title = "Export library report", Filter = "CSV files (*.csv)|*.csv", DefaultExt = "csv",
            FileName = "HekimaLibrary_Report.csv"
        };
        if (save.ShowDialog(this) != DialogResult.OK) return;
        string Escape(object? value)
        {
            string s = Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
            // Avoid spreadsheet formula execution when exporting member/book text.
            if (s.Length > 0 && "=+-@".Contains(s[0])) s = "'" + s;
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        }
        using (var writer = new StreamWriter(save.FileName, false, new UTF8Encoding(true)))
        {
            writer.WriteLine(string.Join(",", table.Columns.Cast<DataColumn>().Select(c => Escape(c.ColumnName))));
            foreach (DataRow row in table.Rows)
                writer.WriteLine(string.Join(",", row.ItemArray.Select(Escape)));
        }
        MessageBox.Show("Report exported successfully.", "Export complete");
    }

    private void Backup()
    {
        if (!_user.IsAdmin) throw new UnauthorizedAccessException("Administrator permissions required.");
        using var save = new SaveFileDialog
        {
            Title = "Save database backup", Filter = "Access database (*.accdb)|*.accdb",
            DefaultExt = "accdb", FileName = "HekimaLibrary_backup_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".accdb"
        };
        if (save.ShowDialog(this) != DialogResult.OK) return;
        if (Path.GetFullPath(save.FileName).Equals(Path.GetFullPath(Db.DatabasePath), StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Choose a different backup filename than the live database.");
        File.Copy(Db.DatabasePath, save.FileName, true);
        Db.Audit(_user.Id, "Backup", "Database", 0);
        MessageBox.Show("Backup file saved. For a full recovery test, verify a restored copy separately.", "Backup complete");
    }

    private void ShowUsers()
    {
        if (!_user.IsAdmin) throw new UnauthorizedAccessException("Administrator only.");
        Activate("Users");
        var tools = Actions();
        var grid = Bound(LibraryService.Users(),
            ("UserID", "User #"), ("Username", "Username"), ("UserRole", "Role"), ("IsActive", "Active"));
        ActionButton(tools, "+ New user", () => ExecuteSafely(UserEditor), true);
        ActionButton(tools, "Enable / disable", () => ExecuteSafely(() =>
        {
            int id = PickedId(grid, "UserID");
            bool enabled = Convert.ToBoolean(grid.CurrentRow!.Cells["IsActive"].Value);
            if (MessageBox.Show(this, enabled ? "Deactivate the selected user?" : "Reactivate the selected user?",
                    "Confirm account change", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            LibraryService.SetUserActive(id, !enabled, _user);
            ShowUsers();
        }), false, 160);
        ActionButton(tools, "Reset password", () => ExecuteSafely(() =>
        {
            int id = PickedId(grid, "UserID");
            using var reset = new EntryDialog("Reset user password");
            reset.AddText("password", "New password", password: true);
            reset.AddText("confirm", "Confirm password", password: true);
            if (reset.ShowDialog(this) != DialogResult.OK) return;
            if (reset.TextValue("password") != reset.TextValue("confirm"))
                throw new InvalidOperationException("Passwords do not match.");
            LibraryService.ResetPassword(id, reset.TextValue("password"), _user);
            MessageBox.Show(this, "Password reset successfully.", "User accounts");
        }), false, 148);
        Present(Page("User accounts", "Administrators manage staff logins and access roles.", tools, grid));
    }

    private void UserEditor()
    {
        if (!_user.IsAdmin) throw new UnauthorizedAccessException("Administrator only.");
        using var dialog = new EntryDialog("Create user account");
        dialog.AddText("user", "Username");
        dialog.AddText("password", "Password", password: true);
        dialog.AddOptions("role", "Role", new[] { "Librarian", "Administrator" }, "Librarian");
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        LibraryService.AddUser(dialog.TextValue("user"), dialog.TextValue("password"), dialog.OptionValue("role"), _user);
        ShowUsers();
    }

    private void ShowSettings()
    {
        if (!_user.IsAdmin) throw new UnauthorizedAccessException("Administrator only.");
        Activate("Settings");
        var tools = Actions();
        ActionButton(tools, "Change fine policy", () => ExecuteSafely(() =>
        {
            using var dialog = new EntryDialog("Library fine policy");
            dialog.AddMoney("fine", "KES per overdue day", Db.FinePerDay());
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            LibraryService.ChangeFinePolicy(dialog.MoneyValue("fine"), _user);
            ShowSettings();
        }), true, 180);
        var info = new Panel { Dock = DockStyle.Fill, BackColor = Theme.White, Padding = new Padding(26) };
        var title = Theme.Label("Current overdue fine policy", 15, true);
        title.Location = new Point(22, 24);
        info.Controls.Add(title);
        var rate = Theme.Label($"KES {Db.FinePerDay():N2} per day", 23, true);
        rate.Location = new Point(22, 78);
        info.Controls.Add(rate);
        var text = Theme.Label("A zero fine rate means overdue loans are tracked without charging a monetary fine.\n" +
            "The rate is applied when books are returned; it does not change earlier recorded fines.", 10);
        text.Location = new Point(23, 146);
        info.Controls.Add(text);
        Present(Page("Fine policy", "Optional daily fines, controlled by the library administrator.", tools, info));
    }

    private void ShowAudit()
    {
        if (!_user.IsAdmin) throw new UnauthorizedAccessException("Administrator only.");
        Activate("Audit");
        var tools = Actions();
        ActionButton(tools, "Refresh", ShowAudit, true, 105);
        var grid = Bound(LibraryService.Audit(),
            ("AuditID", "Log #"), ("Username", "User"), ("ActionName", "Action"),
            ("EntityName", "Record type"), ("RecordID", "Record #"), ("EventAt", "Date / time"));
        Present(Page("Audit trail", "A record of changes made to library records and accounts.", tools, grid));
    }
}
