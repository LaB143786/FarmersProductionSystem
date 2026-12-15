using System.Text.Json;
using FarmersProductionSystem.Models;
using MySql.Data.MySqlClient;

namespace FarmersProductionSystem.Data;

/// <summary>
/// Loads, saves, and resolves local database paths and MySQL connection strings.
/// </summary>
public static class DbSettingsStore
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static string DefaultSettingsPath =>
        Path.Combine(AppContext.BaseDirectory, "db_settings.json");

    public static string ResolveDefaultLocalDatabasePath()
    {
        // Walk up from AppContext.BaseDirectory to find the workspace database/ folder if running from source.
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        for (int i = 0; i < 6 && dir != null; i++)
        {
            string candidateDir = Path.Combine(dir.FullName, "database");
            if (Directory.Exists(candidateDir))
            {
                return Path.Combine(candidateDir, "banana_plantation_db.json");
            }
            dir = dir.Parent;
        }

        return Path.Combine(AppContext.BaseDirectory, "banana_plantation_db.json");
    }

    public static string ResolveLocalDatabasePath(DbSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return string.IsNullOrWhiteSpace(settings.LocalDatabasePath)
            ? ResolveDefaultLocalDatabasePath()
            : settings.LocalDatabasePath.Trim();
    }

    public static DbSettings Load(string? filePath = null)
    {
        string path = filePath ?? DefaultSettingsPath;
        if (!File.Exists(path))
        {
            return new DbSettings
            {
                StorageMode = "Local",
                LocalDatabasePath = ResolveDefaultLocalDatabasePath()
            };
        }

        try
        {
            string json = File.ReadAllText(path);
            var loaded = JsonSerializer.Deserialize<DbSettings>(json) ?? new DbSettings();
            if (string.IsNullOrWhiteSpace(loaded.StorageMode))
            {
                loaded.StorageMode = "Local";
            }
            if (string.IsNullOrWhiteSpace(loaded.LocalDatabasePath))
            {
                loaded.LocalDatabasePath = ResolveDefaultLocalDatabasePath();
            }
            return loaded;
        }
        catch
        {
            return new DbSettings
            {
                StorageMode = "Local",
                LocalDatabasePath = ResolveDefaultLocalDatabasePath()
            };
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
