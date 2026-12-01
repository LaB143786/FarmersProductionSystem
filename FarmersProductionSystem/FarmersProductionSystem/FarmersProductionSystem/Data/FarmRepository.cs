using FarmersProductionSystem.Models;
using MySql.Data.MySqlClient;

namespace FarmersProductionSystem.Data;

/// <summary>
/// Parameterized MySQL data access layer for Phases 1, 2, and 3.
/// </summary>
public sealed class FarmRepository
{
    private DbSettings _settings;

    public FarmRepository(DbSettings settings)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public void UpdateSettings(DbSettings settings)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    private MySqlConnection OpenConnection()
    {
        var conn = new MySqlConnection(DbSettingsStore.BuildConnectionString(_settings, includeDatabase: true));
        conn.Open();
        return conn;
    }

    private List<T> QueryList<T>(string sql, Func<MySqlDataReader, T> map, Action<MySqlCommand>? bind = null)
    {
        var results = new List<T>();
        using var conn = OpenConnection();
        using var cmd = new MySqlCommand(sql, conn);
        bind?.Invoke(cmd);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            results.Add(map(reader));
        }

        return results;
    }

    private int ExecuteNonQuery(string sql, Action<MySqlCommand> bind)
    {
        using var conn = OpenConnection();
        using var cmd = new MySqlCommand(sql, conn);
        bind(cmd);
        return cmd.ExecuteNonQuery();
    }

    private static int? ReadNullableInt(MySqlDataReader r, string col) =>
        r.IsDBNull(r.GetOrdinal(col)) ? null : r.GetInt32(col);

    private static DateTime? ReadNullableDate(MySqlDataReader r, string col) =>
        r.IsDBNull(r.GetOrdinal(col)) ? null : r.GetDateTime(col);

    private static string ReadSafeString(MySqlDataReader r, string col) =>
        r.IsDBNull(r.GetOrdinal(col)) ? string.Empty : r.GetString(col);

    // =========================================================================
    // Phase 1: Plots
    // =========================================================================

    public List<Plot> GetPlots() => QueryList(
        """
        SELECT plot_id, plot_name, location, area_hectares, soil_type, notes, created_at
        FROM plots
        ORDER BY plot_name;
        """,
        r => new Plot
        {
            PlotId = r.GetInt32("plot_id"),
            PlotName = r.GetString("plot_name"),
            Location = ReadSafeString(r, "location"),
            AreaHectares = r.GetDecimal("area_hectares"),
            SoilType = ReadSafeString(r, "soil_type"),
            Notes = ReadSafeString(r, "notes"),
            CreatedAt = r.GetDateTime("created_at")
        });

    public void AddPlot(Plot plot)
    {
        ExecuteNonQuery(
            """
            INSERT INTO plots (plot_name, location, area_hectares, soil_type, notes)
            VALUES (@plot_name, @location, @area_hectares, @soil_type, @notes);
            """,
            cmd => BindPlot(cmd, plot));
    }

    public void UpdatePlot(Plot plot)
    {
        ExecuteNonQuery(
            """
            UPDATE plots
            SET plot_name = @plot_name,
                location = @location,
                area_hectares = @area_hectares,
                soil_type = @soil_type,
                notes = @notes
            WHERE plot_id = @plot_id;
            """,
            cmd =>
            {
                cmd.Parameters.AddWithValue("@plot_id", plot.PlotId);
                BindPlot(cmd, plot);
            });
    }

    public void DeletePlot(int plotId) =>
        ExecuteNonQuery("DELETE FROM plots WHERE plot_id = @id;", cmd => cmd.Parameters.AddWithValue("@id", plotId));

    private static void BindPlot(MySqlCommand cmd, Plot p)
    {
        cmd.Parameters.AddWithValue("@plot_name", p.PlotName.Trim());
        cmd.Parameters.AddWithValue("@location", p.Location.Trim());
        cmd.Parameters.AddWithValue("@area_hectares", p.AreaHectares);
        cmd.Parameters.AddWithValue("@soil_type", p.SoilType.Trim());
        cmd.Parameters.AddWithValue("@notes", p.Notes.Trim());
    }

    // =========================================================================
    // Phase 1: Crops
    // =========================================================================

    public List<Crop> GetCrops() => QueryList(
        """
        SELECT c.crop_id, c.plot_id, p.plot_name, c.crop_name, c.variety,
               c.planted_date, c.expected_harvest_date, c.status, c.notes
        FROM crops c
        INNER JOIN plots p ON p.plot_id = c.plot_id
        ORDER BY c.planted_date DESC, c.crop_id DESC;
        """,
        r => new Crop
        {
            CropId = r.GetInt32("crop_id"),
            PlotId = r.GetInt32("plot_id"),
            PlotName = r.GetString("plot_name"),
            CropName = r.GetString("crop_name"),
            Variety = ReadSafeString(r, "variety"),
            PlantedDate = r.GetDateTime("planted_date"),
            ExpectedHarvestDate = ReadNullableDate(r, "expected_harvest_date"),
            Status = r.GetString("status"),
            Notes = ReadSafeString(r, "notes")
        });

    public void AddCrop(Crop crop)
    {
        ExecuteNonQuery(
            """
            INSERT INTO crops (plot_id, crop_name, variety, planted_date, expected_harvest_date, status, notes)
            VALUES (@plot_id, @crop_name, @variety, @planted_date, @expected_harvest_date, @status, @notes);
            """,
            cmd => BindCrop(cmd, crop));
    }

    public void UpdateCrop(Crop crop)
    {
        ExecuteNonQuery(
            """
            UPDATE crops
            SET plot_id = @plot_id,
                crop_name = @crop_name,
                variety = @variety,
                planted_date = @planted_date,
                expected_harvest_date = @expected_harvest_date,
                status = @status,
                notes = @notes
            WHERE crop_id = @crop_id;
            """,
            cmd =>
            {
                cmd.Parameters.AddWithValue("@crop_id", crop.CropId);
                BindCrop(cmd, crop);
            });
    }

    public void DeleteCrop(int cropId) =>
        ExecuteNonQuery("DELETE FROM crops WHERE crop_id = @id;", cmd => cmd.Parameters.AddWithValue("@id", cropId));

    private static void BindCrop(MySqlCommand cmd, Crop c)
    {
        cmd.Parameters.AddWithValue("@plot_id", c.PlotId);
        cmd.Parameters.AddWithValue("@crop_name", c.CropName.Trim());
        cmd.Parameters.AddWithValue("@variety", c.Variety.Trim());
        cmd.Parameters.AddWithValue("@planted_date", c.PlantedDate.Date);
        cmd.Parameters.AddWithValue("@expected_harvest_date",
            c.ExpectedHarvestDate.HasValue ? c.ExpectedHarvestDate.Value.Date : DBNull.Value);
        cmd.Parameters.AddWithValue("@status", c.Status);
        cmd.Parameters.AddWithValue("@notes", c.Notes.Trim());
    }

    // =========================================================================
    // Phase 1: Harvest Logs
    // =========================================================================

    public List<HarvestLog> GetHarvestLogs() => QueryList(
        """
        SELECT h.harvest_id, h.crop_id, c.crop_name, p.plot_name,
               h.harvest_date, h.quantity_kg, h.quality_grade, h.notes
        FROM harvest_logs h
        INNER JOIN crops c ON c.crop_id = h.crop_id
        INNER JOIN plots p ON p.plot_id = c.plot_id
        ORDER BY h.harvest_date DESC, h.harvest_id DESC;
        """,
        r => new HarvestLog
        {
            HarvestId = r.GetInt32("harvest_id"),
            CropId = r.GetInt32("crop_id"),
            CropName = r.GetString("crop_name"),
            PlotName = r.GetString("plot_name"),
            HarvestDate = r.GetDateTime("harvest_date"),
            QuantityKg = r.GetDecimal("quantity_kg"),
            QualityGrade = ReadSafeString(r, "quality_grade"),
            Notes = ReadSafeString(r, "notes")
        });

    public void AddHarvestLog(HarvestLog log)
    {
        ExecuteNonQuery(
            """
            INSERT INTO harvest_logs (crop_id, harvest_date, quantity_kg, quality_grade, notes)
            VALUES (@crop_id, @harvest_date, @quantity_kg, @quality_grade, @notes);
            """,
            cmd => BindHarvest(cmd, log));
    }

    public void UpdateHarvestLog(HarvestLog log)
    {
        ExecuteNonQuery(
            """
            UPDATE harvest_logs
            SET crop_id = @crop_id,
                harvest_date = @harvest_date,
                quantity_kg = @quantity_kg,
                quality_grade = @quality_grade,
                notes = @notes
            WHERE harvest_id = @harvest_id;
            """,
            cmd =>
            {
                cmd.Parameters.AddWithValue("@harvest_id", log.HarvestId);
                BindHarvest(cmd, log);
            });
    }

    public void DeleteHarvestLog(int harvestId) =>
        ExecuteNonQuery("DELETE FROM harvest_logs WHERE harvest_id = @id;", cmd => cmd.Parameters.AddWithValue("@id", harvestId));

    private static void BindHarvest(MySqlCommand cmd, HarvestLog h)
    {
        cmd.Parameters.AddWithValue("@crop_id", h.CropId);
        cmd.Parameters.AddWithValue("@harvest_date", h.HarvestDate.Date);
        cmd.Parameters.AddWithValue("@quantity_kg", h.QuantityKg);
        cmd.Parameters.AddWithValue("@quality_grade", h.QualityGrade.Trim());
        cmd.Parameters.AddWithValue("@notes", h.Notes.Trim());
    }

    // =========================================================================
    // Phase 2: Expenses
    // =========================================================================

    public List<Expense> GetExpenses() => QueryList(
        """
        SELECT e.expense_id, e.plot_id, COALESCE(p.plot_name, '') AS plot_name,
               e.crop_id, COALESCE(c.crop_name, '') AS crop_name,
               e.expense_date, e.category, e.description, e.amount
        FROM expenses e
        LEFT JOIN plots p ON p.plot_id = e.plot_id
        LEFT JOIN crops c ON c.crop_id = e.crop_id
        ORDER BY e.expense_date DESC, e.expense_id DESC;
        """,
        r => new Expense
        {
            ExpenseId = r.GetInt32("expense_id"),
            PlotId = ReadNullableInt(r, "plot_id"),
            PlotName = ReadSafeString(r, "plot_name"),
            CropId = ReadNullableInt(r, "crop_id"),
            CropName = ReadSafeString(r, "crop_name"),
            ExpenseDate = r.GetDateTime("expense_date"),
            Category = r.GetString("category"),
            Description = ReadSafeString(r, "description"),
            Amount = r.GetDecimal("amount")
        });

    public void AddExpense(Expense expense)
    {
        ExecuteNonQuery(
            """
            INSERT INTO expenses (plot_id, crop_id, expense_date, category, description, amount)
            VALUES (@plot_id, @crop_id, @expense_date, @category, @description, @amount);
            """,
            cmd => BindExpense(cmd, expense));
    }

    public void UpdateExpense(Expense expense)
    {
        ExecuteNonQuery(
            """
            UPDATE expenses
            SET plot_id = @plot_id,
                crop_id = @crop_id,
                expense_date = @expense_date,
                category = @category,
                description = @description,
                amount = @amount
            WHERE expense_id = @expense_id;
            """,
            cmd =>
            {
                cmd.Parameters.AddWithValue("@expense_id", expense.ExpenseId);
                BindExpense(cmd, expense);
            });
    }

    public void DeleteExpense(int expenseId) =>
        ExecuteNonQuery("DELETE FROM expenses WHERE expense_id = @id;", cmd => cmd.Parameters.AddWithValue("@id", expenseId));

    private static void BindExpense(MySqlCommand cmd, Expense e)
    {
        cmd.Parameters.AddWithValue("@plot_id", e.PlotId.HasValue ? e.PlotId.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@crop_id", e.CropId.HasValue ? e.CropId.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@expense_date", e.ExpenseDate.Date);
        cmd.Parameters.AddWithValue("@category", e.Category.Trim());
        cmd.Parameters.AddWithValue("@description", e.Description.Trim());
        cmd.Parameters.AddWithValue("@amount", e.Amount);
    }

    // =========================================================================
    // Phase 2: Sales
    // =========================================================================

    public List<Sale> GetSales() => QueryList(
        """
        SELECT s.sale_id, s.crop_id, COALESCE(c.crop_name, '') AS crop_name,
               s.harvest_id, s.sale_date, s.buyer_name,
               s.quantity_kg, s.price_per_kg, s.total_amount, s.notes
        FROM sales s
        LEFT JOIN crops c ON c.crop_id = s.crop_id
        ORDER BY s.sale_date DESC, s.sale_id DESC;
        """,
        r => new Sale
        {
            SaleId = r.GetInt32("sale_id"),
            CropId = ReadNullableInt(r, "crop_id"),
            CropName = ReadSafeString(r, "crop_name"),
            HarvestId = ReadNullableInt(r, "harvest_id"),
            SaleDate = r.GetDateTime("sale_date"),
            BuyerName = ReadSafeString(r, "buyer_name"),
            QuantityKg = r.GetDecimal("quantity_kg"),
            PricePerKg = r.GetDecimal("price_per_kg"),
            TotalAmount = r.GetDecimal("total_amount"),
            Notes = ReadSafeString(r, "notes")
        });

    public void AddSale(Sale sale)
    {
        ExecuteNonQuery(
            """
            INSERT INTO sales (crop_id, harvest_id, sale_date, buyer_name, quantity_kg, price_per_kg, notes)
            VALUES (@crop_id, @harvest_id, @sale_date, @buyer_name, @quantity_kg, @price_per_kg, @notes);
            """,
            cmd => BindSale(cmd, sale));
    }

    public void UpdateSale(Sale sale)
    {
        ExecuteNonQuery(
            """
            UPDATE sales
            SET crop_id = @crop_id,
                harvest_id = @harvest_id,
                sale_date = @sale_date,
                buyer_name = @buyer_name,
                quantity_kg = @quantity_kg,
                price_per_kg = @price_per_kg,
                notes = @notes
            WHERE sale_id = @sale_id;
            """,
            cmd =>
            {
                cmd.Parameters.AddWithValue("@sale_id", sale.SaleId);
                BindSale(cmd, sale);
            });
    }

    public void DeleteSale(int saleId) =>
        ExecuteNonQuery("DELETE FROM sales WHERE sale_id = @id;", cmd => cmd.Parameters.AddWithValue("@id", saleId));

    private static void BindSale(MySqlCommand cmd, Sale s)
    {
        cmd.Parameters.AddWithValue("@crop_id", s.CropId.HasValue ? s.CropId.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@harvest_id", s.HarvestId.HasValue ? s.HarvestId.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@sale_date", s.SaleDate.Date);
        cmd.Parameters.AddWithValue("@buyer_name", s.BuyerName.Trim());
        cmd.Parameters.AddWithValue("@quantity_kg", s.QuantityKg);
        cmd.Parameters.AddWithValue("@price_per_kg", s.PricePerKg);
        cmd.Parameters.AddWithValue("@notes", s.Notes.Trim());
    }

    // =========================================================================
    // Phase 3: Inventory
    // =========================================================================

    public List<InventoryItem> GetInventoryItems() => QueryList(
        """
        SELECT item_id, item_name, category, quantity, unit, reorder_level, last_updated, notes
        FROM inventory_items
        ORDER BY item_name;
        """,
        r => new InventoryItem
        {
            ItemId = r.GetInt32("item_id"),
            ItemName = r.GetString("item_name"),
            Category = r.GetString("category"),
            Quantity = r.GetDecimal("quantity"),
            Unit = r.GetString("unit"),
            ReorderLevel = r.GetDecimal("reorder_level"),
            LastUpdated = r.GetDateTime("last_updated"),
            Notes = ReadSafeString(r, "notes")
        });

    public void AddInventoryItem(InventoryItem item)
    {
        ExecuteNonQuery(
            """
            INSERT INTO inventory_items (item_name, category, quantity, unit, reorder_level, notes)
            VALUES (@item_name, @category, @quantity, @unit, @reorder_level, @notes);
            """,
            cmd => BindInventory(cmd, item));
    }

    public void UpdateInventoryItem(InventoryItem item)
    {
        ExecuteNonQuery(
            """
            UPDATE inventory_items
            SET item_name = @item_name,
                category = @category,
                quantity = @quantity,
                unit = @unit,
                reorder_level = @reorder_level,
                notes = @notes
            WHERE item_id = @item_id;
            """,
            cmd =>
            {
                cmd.Parameters.AddWithValue("@item_id", item.ItemId);
                BindInventory(cmd, item);
            });
    }

    public void AdjustInventoryQuantity(int itemId, decimal delta)
    {
        ExecuteNonQuery(
            """
            UPDATE inventory_items
            SET quantity = GREATEST(0, quantity + @delta)
            WHERE item_id = @item_id;
            """,
            cmd =>
            {
                cmd.Parameters.AddWithValue("@item_id", itemId);
                cmd.Parameters.AddWithValue("@delta", delta);
            });
    }

    public void DeleteInventoryItem(int itemId) =>
        ExecuteNonQuery("DELETE FROM inventory_items WHERE item_id = @id;", cmd => cmd.Parameters.AddWithValue("@id", itemId));

    private static void BindInventory(MySqlCommand cmd, InventoryItem i)
    {
        cmd.Parameters.AddWithValue("@item_name", i.ItemName.Trim());
        cmd.Parameters.AddWithValue("@category", i.Category.Trim());
        cmd.Parameters.AddWithValue("@quantity", i.Quantity);
        cmd.Parameters.AddWithValue("@unit", i.Unit.Trim());
        cmd.Parameters.AddWithValue("@reorder_level", i.ReorderLevel);
        cmd.Parameters.AddWithValue("@notes", i.Notes.Trim());
    }
}
