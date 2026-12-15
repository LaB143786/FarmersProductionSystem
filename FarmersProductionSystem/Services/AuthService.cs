using System.Security.Cryptography;
using FarmersProductionSystem.Data;
using FarmersProductionSystem.Models;
using MySql.Data.MySqlClient;

namespace FarmersProductionSystem.Services;

/// <summary>Handles account creation and login against the MySQL "users" table.</summary>
public class AuthService
{
    private readonly DbSettings _settings;

    public AuthService(DbSettings settings) => _settings = settings;

    private MySqlConnection Open()
    {
        // Creates the database + all tables (including users) if missing. Safe to repeat.
        DatabaseInitializer.InitializeSchema(_settings);

        var conn = new MySqlConnection(
            DbSettingsStore.BuildConnectionString(_settings, includeDatabase: true));
        conn.Open();
        return conn;
    }

    public (bool Ok, string Message) Register(string idNumber, string fullName, string password)
    {
        if (string.IsNullOrWhiteSpace(idNumber) || string.IsNullOrWhiteSpace(fullName))
            return (false, "ID Number and Full Name are required.");
        if (string.IsNullOrEmpty(password) || password.Length < 6)
            return (false, "Password must be at least 6 characters.");

        try
        {
            using var conn = Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO users (id_number, full_name, password_hash) VALUES (@id, @name, @hash)",
                conn);
            cmd.Parameters.AddWithValue("@id", idNumber.Trim());
            cmd.Parameters.AddWithValue("@name", fullName.Trim());
            cmd.Parameters.AddWithValue("@hash", HashPassword(password));
            cmd.ExecuteNonQuery();
            return (true, "Account created. You can log in now.");
        }
        catch (MySqlException ex) when (ex.Number == 1062) // duplicate ID number
        {
            return (false, "That ID Number is already registered.");
        }
        catch (Exception ex)
        {
            return (false, "Database error: " + ex.Message);
        }
    }

    public (bool Ok, int UserId, string Name, string Message) Login(string idNumber, string password)
    {
        if (string.IsNullOrWhiteSpace(idNumber) || string.IsNullOrEmpty(password))
            return (false, 0, "", "Enter your ID Number and Password.");

        try
        {
            using var conn = Open();
            using var cmd = new MySqlCommand(
                "SELECT user_id, full_name, password_hash FROM users WHERE id_number = @id",
                conn);
            cmd.Parameters.AddWithValue("@id", idNumber.Trim());
            using var r = cmd.ExecuteReader();

            if (!r.Read() || !VerifyPassword(password, r.GetString("password_hash")))
                return (false, 0, "", "Invalid ID Number or Password.");

            return (true, r.GetInt32("user_id"), r.GetString("full_name"), "OK");
        }
        catch (Exception ex)
        {
            return (false, 0, "", "Database error: " + ex.Message);
        }
    }

    // ---- Password hashing (PBKDF2 + random salt) ----
    private static string HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
        return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    private static bool VerifyPassword(string password, string stored)
    {
        var parts = stored.Split(':');
        if (parts.Length != 2) return false;
        byte[] salt = Convert.FromBase64String(parts[0]);
        byte[] expected = Convert.FromBase64String(parts[1]);
        byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(expected, actual);
    }
}