using System.Data;
using Microsoft.Data.SqlClient;
using FuelManagementSystem.Data;
using FuelManagementSystem.Models;
using FuelManagementSystem.Utilities;

namespace FuelManagementSystem.Services;

public static class AuthService
{
    private static readonly Dictionary<string, string> AllowedCredentials = new(StringComparer.Ordinal)
    {
        ["superadmin"] = "Super@123",
        ["admin1"]     = "Admin@123",
        ["admin2"]     = "Admin@123",
        ["admin3"]     = "Admin@123",
        ["customer1"]  = "Customer@123",
        ["customer2"]  = "Customer@123"
    };

    public static User? Authenticate(string username, string password, out string error)
    {
        error = string.Empty;
        string uname = username.Trim();

        // Exact case-sensitive check for the 6 allowed accounts & their exact passwords
        if (!AllowedCredentials.TryGetValue(uname, out string? expectedPass) ||
            !string.Equals(password, expectedPass, StringComparison.Ordinal))
        {
            error = "Invalid username or password.";
            return null;
        }

        DataTable dt = DatabaseHelper.QueryTable(
            @"SELECT UserId, FullName, Username, Email, Phone, [Password], Role, IsActive, CreatedAt
              FROM dbo.Users
              WHERE Username = @Username",
            new SqlParameter("@Username", uname));

        if (dt.Rows.Count == 0 ||
            !string.Equals(dt.Rows[0]["Username"]?.ToString(), uname, StringComparison.Ordinal) ||
            !string.Equals(dt.Rows[0]["Password"]?.ToString(), password, StringComparison.Ordinal))
        {
            error = "Invalid username or password.";
            return null;
        }

        DataRow r = dt.Rows[0];
        bool isActive = Convert.ToBoolean(r["IsActive"]);
        if (!isActive)
        {
            error = "Your account has been suspended. Please contact System Admin.";
            return null;
        }

        var user = MapUser(r);
        return user;
    }

    public static bool RegisterCustomer(string fullName, string username, string email, string phone, string password, out string error)
    {
        error = string.Empty;
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(password))
        {
            error = "All fields are required.";
            return false;
        }

        object? exists = DatabaseHelper.ExecuteScalar(
            "SELECT COUNT(1) FROM dbo.Users WHERE Username = @Username",
            new SqlParameter("@Username", username.Trim()));

        if (Convert.ToInt32(exists) > 0)
        {
            error = "Username is already taken.";
            return false;
        }

        DatabaseHelper.ExecuteNonQuery(
            @"INSERT INTO dbo.Users (FullName, Username, Email, Phone, [Password], Role, IsActive)
              VALUES (@FullName, @Username, @Email, @Phone, @Password, 'Customer', 1)",
            new SqlParameter("@FullName", fullName.Trim()),
            new SqlParameter("@Username", username.Trim()),
            new SqlParameter("@Email", email.Trim()),
            new SqlParameter("@Phone", phone.Trim()),
            new SqlParameter("@Password", password));

        return true;
    }

    public static bool ResetPassword(string username, string emailOrPhone, string newPassword, out string error)
    {
        error = string.Empty;
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(emailOrPhone) || string.IsNullOrWhiteSpace(newPassword))
        {
            error = "All fields are required.";
            return false;
        }

        object? uid = DatabaseHelper.ExecuteScalar(
            @"SELECT UserId FROM dbo.Users
              WHERE Role IN ('Customer', 'Admin') AND Username = @U AND (Email = @EP OR Phone = @EP)",
            new SqlParameter("@U", username.Trim()),
            new SqlParameter("@EP", emailOrPhone.Trim()));

        if (uid == null)
        {
            error = "No matching Customer or Station Admin account found with that Username and Email/Phone.";
            return false;
        }

        DatabaseHelper.ExecuteNonQuery(
            "UPDATE dbo.Users SET [Password] = @P WHERE UserId = @Id",
            new SqlParameter("@P", newPassword),
            new SqlParameter("@Id", Convert.ToInt32(uid)));
        return true;
    }

    public static User? RefreshUser(int userId)
    {
        DataTable dt = DatabaseHelper.QueryTable(
            @"SELECT UserId, FullName, Username, Email, Phone, Role, IsActive, CreatedAt
              FROM dbo.Users WHERE UserId = @Id",
            new SqlParameter("@Id", userId));

        return dt.Rows.Count > 0 ? MapUser(dt.Rows[0]) : null;
    }

    private static User MapUser(DataRow r) => new()
    {
        UserId = Convert.ToInt32(r["UserId"]),
        FullName = r["FullName"].ToString() ?? string.Empty,
        Username = r["Username"].ToString() ?? string.Empty,
        Email = r["Email"].ToString() ?? string.Empty,
        Phone = r["Phone"].ToString() ?? string.Empty,
        Role = r["Role"].ToString() ?? "Customer",
        IsActive = Convert.ToBoolean(r["IsActive"]),
        CreatedAt = Convert.ToDateTime(r["CreatedAt"])
    };
}
