using System.Data;
using System.Data.OleDb;
using System.Security.Cryptography;

namespace HekimaLibrarySystem.Services;

// All SQL parameters use positional '?' placeholders (the order is important in OleDb).
public static class Db
{
    public static string DatabasePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        "HekimaLibrary", "HekimaLibrary.accdb");

    private static string ConnectionString =>
        $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={DatabasePath};Persist Security Info=False;";

    public static OleDbConnection Open()
    {
        var connection = new OleDbConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    public static void VerifySetup()
    {
        if (!File.Exists(DatabasePath))
            throw new FileNotFoundException("Create the database at:\n" + DatabasePath);
        _ = Scalar("SELECT COUNT(*) FROM [AppUsers]");
        _ = Scalar("SELECT COUNT(*) FROM [Books]");
    }

    private static OleDbCommand Command(string sql, OleDbConnection connection,
        OleDbTransaction? tx, params object?[] args)
    {
        var cmd = new OleDbCommand(sql, connection);
        if (tx != null) cmd.Transaction = tx;
        foreach (object? arg in args)
        {
            var p = cmd.CreateParameter();
            if (arg is decimal) p.OleDbType = OleDbType.Currency;
            else if (arg is DateTime) p.OleDbType = OleDbType.Date;
            else if (arg is bool) p.OleDbType = OleDbType.Boolean;
            else if (arg == null) p.OleDbType = OleDbType.Date; // ReturnDate is nullable.
            else if (arg is int or long) p.OleDbType = OleDbType.Integer;
            else p.OleDbType = OleDbType.VarWChar;
            p.Value = arg ?? DBNull.Value;
            cmd.Parameters.Add(p);
        }
        return cmd;
    }

    public static DataTable Query(string sql, params object?[] args)
    {
        using var connection = Open();
        using var command = Command(sql, connection, null, args);
        using var reader = command.ExecuteReader();
        var data = new DataTable();
        if (reader != null) data.Load(reader);
        return data;
    }

    public static object? Scalar(string sql, params object?[] args)
    {
        using var connection = Open();
        using var command = Command(sql, connection, null, args);
        object? value = command.ExecuteScalar();
        return value is DBNull ? null : value;
    }

    public static int Count(string sql, params object?[] args)
        => Convert.ToInt32(Scalar(sql, args) ?? 0);

    public static int Execute(string sql, params object?[] args)
    {
        using var connection = Open();
        using var command = Command(sql, connection, null, args);
        return command.ExecuteNonQuery();
    }

    public static int Insert(string sql, params object?[] args)
    {
        using var connection = Open();
        using var command = Command(sql, connection, null, args);
        command.ExecuteNonQuery();
        using var idCommand = new OleDbCommand("SELECT @@IDENTITY", connection);
        return Convert.ToInt32(idCommand.ExecuteScalar());
    }

    public static T WithTransaction<T>(Func<OleDbConnection, OleDbTransaction, T> work)
    {
        using var connection = Open();
        using var tx = connection.BeginTransaction();
        try
        {
            T result = work(connection, tx);
            tx.Commit();
            return result;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public static object? TxScalar(OleDbConnection conn, OleDbTransaction tx,
        string sql, params object?[] args)
    {
        using var cmd = Command(sql, conn, tx, args);
        object? result = cmd.ExecuteScalar();
        return result is DBNull ? null : result;
    }

    public static int TxExecute(OleDbConnection conn, OleDbTransaction tx,
        string sql, params object?[] args)
    {
        using var cmd = Command(sql, conn, tx, args);
        return cmd.ExecuteNonQuery();
    }

    public static int TxInsert(OleDbConnection conn, OleDbTransaction tx,
        string sql, params object?[] args)
    {
        using var cmd = Command(sql, conn, tx, args);
        cmd.ExecuteNonQuery();
        using var idCmd = new OleDbCommand("SELECT @@IDENTITY", conn, tx);
        return Convert.ToInt32(idCmd.ExecuteScalar());
    }

    public static void Audit(int userId, string action, string entity, int recordId)
    {
        Execute("INSERT INTO [AuditLogs] ([UserID],[ActionName],[EntityName],[RecordID],[EventAt]) VALUES (?,?,?,?,?)",
            userId, action, entity, recordId, DateTime.Now);
    }

    public static void TxAudit(OleDbConnection conn, OleDbTransaction tx,
        int userId, string action, string entity, int recordId)
    {
        TxExecute(conn, tx,
            "INSERT INTO [AuditLogs] ([UserID],[ActionName],[EntityName],[RecordID],[EventAt]) VALUES (?,?,?,?,?)",
            userId, action, entity, recordId, DateTime.Now);
    }

    // Passwords are salted and hashed; no fixed demo password is shipped.
    public static string HashPassword(string password)
    {
        const int iterations = 120000;
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt,
            iterations, HashAlgorithmName.SHA256, 32);
        return $"{iterations}:{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    public static bool VerifyPassword(string password, string stored)
    {
        try
        {
            string[] parts = stored.Split(':');
            if (parts.Length != 3) return false;
            int iterations = int.Parse(parts[0]);
            if (iterations < 10000 || iterations > 1000000) return false;
            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] expected = Convert.FromBase64String(parts[2]);
            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt,
                iterations, HashAlgorithmName.SHA256, expected.Length);
            return CryptographicOperations.FixedTimeEquals(expected, actual);
        }
        catch { return false; }
    }

    public static decimal FinePerDay()
    {
        object? value = Scalar("SELECT [SettingValue] FROM [Settings] WHERE [SettingKey]='FinePerDay'");
        return decimal.TryParse(Convert.ToString(value), System.Globalization.NumberStyles.Number,
            System.Globalization.CultureInfo.InvariantCulture, out decimal amount) ? amount : 0m;
    }
}

public sealed record LoggedInUser(int Id, string Username, string Role)
{
    public bool IsAdmin => Role.Equals("Administrator", StringComparison.OrdinalIgnoreCase);
}
