using System.Text.RegularExpressions;
using FarmersProductionSystem.Models;
using MySql.Data.MySqlClient;

namespace FarmersProductionSystem.Data;

/// <summary>
/// Tests MySQL connectivity and initializes the schema for MySQL Workbench integration.
/// </summary>
public static partial class DatabaseInitializer
{
    [GeneratedRegex("^[a-zA-Z0-9_]+$")]
    private static partial Regex SafeIdentifierRegex();

    public static bool TryTestConnection(DbSettings settings, out string message)
    {
        try
        {
            using var conn = new MySqlConnection(DbSettingsStore.BuildConnectionString(settings, includeDatabase: true));
            conn.Open();
            message = $"Connected to MySQL {conn.ServerVersion} ({settings.Database}).";
            return true;
        }
        catch (Exception ex)
        {
            message = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// Creates the target database (if needed) and all tables/views for Phases 1 to 3.
    /// </summary>
    public static void InitializeSchema(DbSettings settings)
    {
        string dbName = string.IsNullOrWhiteSpace(settings.Database)
            ? "farmers_production_db"
            : settings.Database.Trim();

        if (!SafeIdentifierRegex().IsMatch(dbName))
        {
            throw new ArgumentException("Database name must contain only letters, digits, and underscores.");
        }

        using var serverConn = new MySqlConnection(DbSettingsStore.BuildConnectionString(settings, includeDatabase: false));
        serverConn.Open();

        using (var createDbCmd = new MySqlCommand(
            $"CREATE DATABASE IF NOT EXISTS `{dbName}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;",
            serverConn))
        {
            createDbCmd.ExecuteNonQuery();
        }

        using var dbConn = new MySqlConnection(DbSettingsStore.BuildConnectionString(settings, includeDatabase: true));
        dbConn.Open();

        foreach (string ddl in SchemaStatements)
        {
            using var cmd = new MySqlCommand(ddl, dbConn);
            cmd.ExecuteNonQuery();
        }
    }

    public static IReadOnlyList<string> SchemaStatements { get; } =
    [
        """
        CREATE TABLE IF NOT EXISTS plots (
            plot_id        INT AUTO_INCREMENT PRIMARY KEY,
            plot_name      VARCHAR(100) NOT NULL,
            location       VARCHAR(150) NOT NULL DEFAULT '',
            area_hectares  DECIMAL(10, 2) NOT NULL DEFAULT 0.00,
            soil_type      VARCHAR(80) NOT NULL DEFAULT '',
            notes          VARCHAR(500) NOT NULL DEFAULT '',
            created_at     TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
        ) ENGINE=InnoDB;
        """,
        """
        CREATE TABLE IF NOT EXISTS crops (
            crop_id                INT AUTO_INCREMENT PRIMARY KEY,
            plot_id                INT NOT NULL,
            crop_name              VARCHAR(100) NOT NULL,
            variety                VARCHAR(100) NOT NULL DEFAULT '',
            planted_date           DATE NOT NULL,
            expected_harvest_date  DATE NULL,
            status                 ENUM('Planned', 'Growing', 'Harvested', 'Failed') NOT NULL DEFAULT 'Growing',
            notes                  VARCHAR(500) NOT NULL DEFAULT '',
            CONSTRAINT fk_crops_plot
                FOREIGN KEY (plot_id) REFERENCES plots(plot_id)
                ON DELETE RESTRICT ON UPDATE CASCADE
        ) ENGINE=InnoDB;
        """,
        """
        CREATE TABLE IF NOT EXISTS harvest_logs (
            harvest_id     INT AUTO_INCREMENT PRIMARY KEY,
            crop_id        INT NOT NULL,
            harvest_date   DATE NOT NULL,
            quantity_kg    DECIMAL(12, 2) NOT NULL DEFAULT 0.00,
            quality_grade  VARCHAR(30) NOT NULL DEFAULT 'Grade A',
            notes          VARCHAR(500) NOT NULL DEFAULT '',
            CONSTRAINT fk_harvest_crop
                FOREIGN KEY (crop_id) REFERENCES crops(crop_id)
                ON DELETE RESTRICT ON UPDATE CASCADE
        ) ENGINE=InnoDB;
        """,
        """
        CREATE TABLE IF NOT EXISTS expenses (
            expense_id    INT AUTO_INCREMENT PRIMARY KEY,
            plot_id       INT NULL,
            crop_id       INT NULL,
            expense_date  DATE NOT NULL,
            category      VARCHAR(80) NOT NULL,
            description   VARCHAR(255) NOT NULL DEFAULT '',
            amount        DECIMAL(12, 2) NOT NULL DEFAULT 0.00,
            CONSTRAINT fk_expense_plot
                FOREIGN KEY (plot_id) REFERENCES plots(plot_id)
                ON DELETE SET NULL ON UPDATE CASCADE,
            CONSTRAINT fk_expense_crop
                FOREIGN KEY (crop_id) REFERENCES crops(crop_id)
                ON DELETE SET NULL ON UPDATE CASCADE
        ) ENGINE=InnoDB;
        """,
        """
        CREATE TABLE IF NOT EXISTS sales (
            sale_id       INT AUTO_INCREMENT PRIMARY KEY,
            crop_id       INT NULL,
            harvest_id    INT NULL,
            sale_date     DATE NOT NULL,
            buyer_name    VARCHAR(150) NOT NULL DEFAULT '',
            quantity_kg   DECIMAL(12, 2) NOT NULL DEFAULT 0.00,
            price_per_kg  DECIMAL(12, 2) NOT NULL DEFAULT 0.00,
            total_amount  DECIMAL(14, 2) AS (ROUND(quantity_kg * price_per_kg, 2)) STORED,
            notes         VARCHAR(500) NOT NULL DEFAULT '',
            CONSTRAINT fk_sale_crop
                FOREIGN KEY (crop_id) REFERENCES crops(crop_id)
                ON DELETE SET NULL ON UPDATE CASCADE,
            CONSTRAINT fk_sale_harvest
                FOREIGN KEY (harvest_id) REFERENCES harvest_logs(harvest_id)
                ON DELETE SET NULL ON UPDATE CASCADE
        ) ENGINE=InnoDB;
        """,
        """
        CREATE TABLE IF NOT EXISTS inventory_items (
            item_id        INT AUTO_INCREMENT PRIMARY KEY,
            item_name      VARCHAR(120) NOT NULL,
            category       VARCHAR(80) NOT NULL,
            quantity       DECIMAL(12, 2) NOT NULL DEFAULT 0.00,
            unit           VARCHAR(30) NOT NULL DEFAULT 'kg',
            reorder_level  DECIMAL(12, 2) NOT NULL DEFAULT 10.00,
            last_updated   TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
            notes          VARCHAR(500) NOT NULL DEFAULT ''
        ) ENGINE=InnoDB;
        """,
        """
        CREATE OR REPLACE VIEW vw_crop_production_summary AS
        SELECT
            c.crop_id,
            p.plot_name,
            c.crop_name,
            c.variety,
            c.status,
            c.planted_date,
            c.expected_harvest_date,
            COALESCE(h.total_harvest_kg, 0.00) AS total_harvest_kg,
            COALESCE(h.harvest_count, 0)       AS harvest_count,
            COALESCE(s.total_sales_amount, 0.00) AS total_sales_amount,
            COALESCE(e.total_expenses, 0.00)     AS total_expenses,
            COALESCE(s.total_sales_amount, 0.00) - COALESCE(e.total_expenses, 0.00) AS net_profit
        FROM crops c
        INNER JOIN plots p ON p.plot_id = c.plot_id
        LEFT JOIN (
            SELECT crop_id, SUM(quantity_kg) AS total_harvest_kg, COUNT(*) AS harvest_count
            FROM harvest_logs
            GROUP BY crop_id
        ) h ON h.crop_id = c.crop_id
        LEFT JOIN (
            SELECT crop_id, SUM(total_amount) AS total_sales_amount
            FROM sales
            GROUP BY crop_id
        ) s ON s.crop_id = c.crop_id
        LEFT JOIN (
            SELECT crop_id, SUM(amount) AS total_expenses
            FROM expenses
            GROUP BY crop_id
        ) e ON e.crop_id = c.crop_id;
        """
    ];
}
