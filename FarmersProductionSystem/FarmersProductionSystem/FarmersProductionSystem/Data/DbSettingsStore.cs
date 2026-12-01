using System.Text.Json;
using FarmersProductionSystem.Models;
using MySql.Data.MySqlClient;

namespace FarmersProductionSystem.Data;

/// <summary>
/// Loads, saves, and builds MySQL connection strings from local JSON settings.
/// </summary>
public static class DbSettingsStore
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static string DefaultSettingsPath =>
        Path.Combine(AppContext.BaseDirectory, "mysql_settings.json");

    public static DbSettings Load(string? filePath = null)
    {
        string path = filePath ?? DefaultSettingsPath;
        if (!File.Exists(path))
        {
            return new DbSettings();
        }

        try
        {
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<DbSettings>(json) ?? new DbSettings();
        }
        catch
        {
            return new DbSettings();
        }
    }

    public static void Save(DbSettings settings, string? filePath = null)
    {
        ArgumentNullException.ThrowIfNull(settings);
        string path = filePath ?? DefaultSettingsPath;
        string? dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrWhiteSpace(dir))
        {
            Directory.CreateDirectory(dir);
        }

        string json = JsonSerializer.Serialize(settings, JsonOptions);
        File.WriteAllText(path, json);
    }

    public static string BuildConnectionString(DbSettings settings, bool includeDatabase = true)
    {
        ArgumentNullException.ThrowIfNull(settings);
        var builder = new MySqlConnectionStringBuilder
        {
            Server = string.IsNullOrWhiteSpace(settings.Host) ? "localhost" : settings.Host.Trim(),
            Port = settings.Port == 0 ? 3306u : settings.Port,
            UserID = string.IsNullOrWhiteSpace(settings.Username) ? "root" : settings.Username.Trim(),
            Password = settings.Password ?? string.Empty,
            ConnectionTimeout = 5
        };

        if (includeDatabase && !string.IsNullOrWhiteSpace(settings.Database))
        {
            builder.Database = settings.Database.Trim();
        }

        return builder.ConnectionString;
    }
}
