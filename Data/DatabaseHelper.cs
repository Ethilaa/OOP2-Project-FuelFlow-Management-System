using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace FuelManagementSystem.Data;

public static class DatabaseHelper
{
    private static string? _connectionString;

    public static string ConnectionString
    {
        get
        {
            if (!string.IsNullOrEmpty(_connectionString))
                return _connectionString;

            string configPath = Path.Combine(AppContext.BaseDirectory, "dbconfig.json");
            if (File.Exists(configPath))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(configPath));
                if (doc.RootElement.TryGetProperty("ConnectionString", out var prop))
                {
                    _connectionString = prop.GetString();
                }
            }

            _connectionString ??= "Server=.\\MSSQL;Database=FuelManagementDB;Integrated Security=True;TrustServerCertificate=True;";
            return _connectionString;
        }
    }

    public static SqlConnection GetConnection() => new(ConnectionString);

    public static DataTable QueryTable(string sql, params SqlParameter[] parameters)
    {
        using var conn = GetConnection();
        using var cmd = new SqlCommand(sql, conn);
        if (parameters.Length > 0)
            cmd.Parameters.AddRange(parameters);

        using var adapter = new SqlDataAdapter(cmd);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
    {
        using var conn = GetConnection();
        conn.Open();
        using var cmd = new SqlCommand(sql, conn);
        if (parameters.Length > 0)
            cmd.Parameters.AddRange(parameters);
        return cmd.ExecuteNonQuery();
    }

    public static object? ExecuteScalar(string sql, params SqlParameter[] parameters)
    {
        using var conn = GetConnection();
        conn.Open();
        using var cmd = new SqlCommand(sql, conn);
        if (parameters.Length > 0)
            cmd.Parameters.AddRange(parameters);
        var val = cmd.ExecuteScalar();
        return val == DBNull.Value ? null : val;
    }

    public static void ExecuteInTransaction(Action<SqlConnection, SqlTransaction> work)
    {
        using var conn = GetConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            work(conn, tx);
            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public static bool TestConnection(out string error)
    {
        try
        {
            using var conn = GetConnection();
            conn.Open();
            error = string.Empty;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }
}
