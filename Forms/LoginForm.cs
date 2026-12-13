using System.Drawing;
using System.Windows.Forms;
using HekimaLibrarySystem.Services;

namespace HekimaLibrarySystem.Forms;

public sealed class LoginForm : Form
{
    private readonly TextBox _username = new();
    private readonly TextBox _password = new();
    private readonly Label _message = Theme.Label("");
    private Button _setupButton = null!;

    public LoginForm()
    {
        Text = "Hekima Library | Sign in";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(480, 520);
        MinimumSize = new Size(470, 540);
        BackColor = Theme.White;
        Font = Theme.Font();
        AutoScaleMode = AutoScaleMode.Font;

        var hero = Theme.Brand(true);
        var body = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(37, 22, 37, 18),
            ColumnCount = 1, RowCount = 9, BackColor = Theme.White
        };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 27));
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 18));
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var welcome = Theme.Label("Welcome to the library", 18, true);
        body.Controls.Add(welcome, 0, 0);
        body.Controls.Add(Theme.Label("Username", 10, true), 0, 1);
        ConfigureInput(_username);
        body.Controls.Add(_username, 0, 2);
        body.Controls.Add(Theme.Label("Password", 10, true), 0, 3);
        ConfigureInput(_password);
        _password.UseSystemPasswordChar = true;
        body.Controls.Add(_password, 0, 4);
        var enter = Theme.Button("SIGN IN", true, 200);
        enter.Dock = DockStyle.Fill;
        enter.Click += (_, _) => SignIn();
        body.Controls.Add(enter, 0, 6);
        _message.ForeColor = Theme.Muted;
        _message.TextAlign = ContentAlignment.MiddleCenter;
        _message.Dock = DockStyle.Fill;
        body.Controls.Add(_message, 0, 7);
        _setupButton = Theme.Button("Create first administrator", false, 200);
        _setupButton.Dock = DockStyle.Top;
        _setupButton.Visible = Db.Count("SELECT COUNT(*) FROM [AppUsers]") == 0;
        _setupButton.Click += (_, _) => CreateFirstAdmin();
        body.Controls.Add(_setupButton, 0, 8);
        var container = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1,
            BackColor = Theme.White, Margin = new Padding(0)
        };
        container.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));
        container.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        container.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        hero.Dock = DockStyle.Fill;
        body.Dock = DockStyle.Fill;
        container.Controls.Add(hero, 0, 0);
        container.Controls.Add(body, 0, 1);
        Controls.Add(container);
        AcceptButton = enter;
        if (_setupButton.Visible) _message.Text = "First run: create your administrator account.";
    }

    private static void ConfigureInput(TextBox t)
    {
        t.Dock = DockStyle.Fill;
        t.Font = Theme.Font(11);
        t.BorderStyle = BorderStyle.FixedSingle;
        t.BackColor = Theme.White;
        t.Margin = new Padding(0, 0, 0, 5);
    }

    private void CreateFirstAdmin()
    {
        if (Db.Count("SELECT COUNT(*) FROM [AppUsers]") != 0)
        {
            MessageBox.Show("An administrator already exists."); return;
        }
        using var dialog = new EntryDialog("Create administrator account");
        dialog.AddText("username", "Username");
        dialog.AddText("password", "Password (8 characters minimum)", password: true);
        dialog.AddText("repeat", "Confirm password", password: true);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            string name = dialog.TextValue("username").Trim();
            string password = dialog.TextValue("password");
            if (name.Length < 3 || password.Length < 8 || password != dialog.TextValue("repeat"))
                throw new InvalidOperationException("Use a username of at least 3 characters and matching passwords of 8 or more characters.");
            Db.Insert("INSERT INTO [AppUsers] ([Username],[PasswordHash],[UserRole],[IsActive]) VALUES (?,?,?,?)",
                name, Db.HashPassword(password), "Administrator", true);
            MessageBox.Show("Administrator created. You can now sign in.", "Setup complete");
            _username.Text = name;
            _setupButton.Visible = false;
            _message.Text = "Your administrator account is ready.";
            _password.Focus();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Unable to create account"); }
    }

    private void SignIn()
    {
        try
        {
            var users = Db.Query("SELECT [UserID],[Username],[PasswordHash],[UserRole],[IsActive] " +
                "FROM [AppUsers] WHERE [Username]=?", _username.Text.Trim());
            if (users.Rows.Count == 0 || !Convert.ToBoolean(users.Rows[0]["IsActive"]) ||
                !Db.VerifyPassword(_password.Text, Convert.ToString(users.Rows[0]["PasswordHash"]) ?? ""))
            {
                _message.Text = "Invalid username or password.";
                _password.Clear(); return;
            }
            var row = users.Rows[0];
            var loggedIn = new LoggedInUser(Convert.ToInt32(row["UserID"]),
                Convert.ToString(row["Username"]) ?? "", Convert.ToString(row["UserRole"]) ?? "Librarian");
            Hide();
            using (var main = new MainForm(loggedIn)) main.ShowDialog(this);
            _password.Clear();
            _message.Text = "Signed out.";
            Show();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Login error"); }
    }
}
