using System.Security.Cryptography;
using System.Text;
using Npgsql;
using CRM.Model;

namespace CRM.Services;

public class UserStateService
{
    public bool IsLoggedIn { get; private set; }
    public Employee? CurrentUser { get; private set; }

    public event Action? OnChange;

    public bool Login(string username, string password)
    {
        try
        {
            using var conn = new MyConnection().GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"SELECT employeeid, name, email, phone, role, username, password 
                                FROM employee 
                                WHERE username = @username";
            cmd.Parameters.AddWithValue("username", username);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                string dbPassword = reader.GetString(6); // password ที่ hash เก็บไว้
                if (dbPassword == HashPassword(password)) // ✅ ตรวจสอบด้วย hash เดียวกัน
                {
                    IsLoggedIn = true;
                    CurrentUser = new Employee
                    {
                        EmployeeId = reader.GetInt32(0),
                        Name       = reader.GetString(1),
                        Email      = reader.GetString(2),
                        Phone      = reader.IsDBNull(3) ? "" : reader.GetString(3),
                        Role       = reader.GetString(4),
                        Username   = reader.GetString(5)
                    };
                    NotifyStateChanged();
                    return true;
                }
            }
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Login error: " + ex.Message);
            return false;
        }
    }

    public bool Logout()
    {
        IsLoggedIn = false;
        CurrentUser = null;
        NotifyStateChanged();
        return true;
    }

    private void NotifyStateChanged() => OnChange?.Invoke();

    // ✅ ใช้ SHA256 + Base64 (ตรงกับที่คุณมีอยู่แล้ว)
    private static string HashPassword(string password)
    {
        using (var sha256 = SHA256.Create())
        {
            byte[] hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}
