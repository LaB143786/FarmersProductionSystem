using FarmersProductionSystem.Models;
using MySql.Data.MySqlClient;

namespace FarmersProductionSystem.Data;

/// <summary>
/// Unified data access layer supporting both Local File Database (default) and MySQL Workbench Server
/// across Phases 1, 2, 3, and 4.
/// </summary>
public sealed class FarmRepository
{
    private DbSettings _settings;
    private LocalDatabaseStore _localStore;

    public FarmRepository(DbSettings settings)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _localStore = new LocalDatabaseStore(DbSettingsStore.ResolveLocalDatabasePath(_settings));
        if (_settings.IsLocalMode)
        {
            _localStore.InitializeIfMissing();
        }
    }

    public bool IsLocalMode => _settings.IsLocalMode;
    public string LocalFilePath => _localStore.FilePath;

    public void UpdateSettings(DbSettings settings)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _localStore = new LocalDatabaseStore(DbSettingsStore.ResolveLocalDatabasePath(_settings));
        if (_settings.IsLocalMode)
        {
            _localStore.InitializeIfMissing();
        }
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
    // Phase 1A: Plots
    // =========================================================================

    public List<Plot> GetPlots() => _settings.IsLocalMode
        ? _localStore.GetPlots()
        : QueryList(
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
        if (_settings.IsLocalMode)
        {
            _localStore.AddPlot(plot);
            return;
        }

        ExecuteNonQuery(
            """
            INSERT INTO plots (plot_name, location, area_hectares, soil_type, notes)
            VALUES (@plot_name, @location, @area_hectares, @soil_type, @notes);
            """,
            cmd => BindPlot(cmd, plot));
    }

    public void UpdatePlot(Plot plot)
    {
        if (_settings.IsLocalMode)
        {
            _localStore.UpdatePlot(plot);
            return;
        }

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

    public void DeletePlot(int plotId)
    {
        if (_settings.IsLocalMode)
        {
            _localStore.DeletePlot(plotId);
            return;
        }

        ExecuteNonQuery("DELETE FROM plots WHERE plot_id = @id;", cmd => cmd.Parameters.AddWithValue("@id", plotId));
    }

    private static void BindPlot(MySqlCommand cmd, Plot p)
    {
        cmd.Parameters.AddWithValue("@plot_name", p.PlotName.Trim());
        cmd.Parameters.AddWithValue("@location", p.Location.Trim());
        cmd.Parameters.AddWithValue("@area_hectares", p.AreaHectares);
        cmd.Parameters.AddWithValue("@soil_type", p.SoilType.Trim());
        cmd.Parameters.AddWithValue("@notes", p.Notes.Trim());
    }

    // =========================================================================
    // Phase 1B: Banana Crops
    // =========================================================================

    public List<Crop> GetCrops() => _settings.IsLocalMode
        ? _localStore.GetCrops()
        : QueryList(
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
        if (_settings.IsLocalMode)
        {
            _localStore.AddCrop(crop);
            return;
        }

        ExecuteNonQuery(
            """
            INSERT INTO crops (plot_id, crop_name, variety, planted_date, expected_harvest_date, status, notes)
            VALUES (@plot_id, @crop_name, @variety, @planted_date, @expected_harvest_date, @status, @notes);
            """,
            cmd => BindCrop(cmd, crop));
    }

    public void UpdateCrop(Crop crop)
    {
        if (_settings.IsLocalMode)
        {
            _localStore.UpdateCrop(crop);
            return;
        }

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

    public void DeleteCrop(int cropId)
    {
        if (_settings.IsLocalMode)
        {
            _localStore.DeleteCrop(cropId);
            return;
        }

        ExecuteNonQuery("DELETE FROM crops WHERE crop_id = @id;", cmd => cmd.Parameters.AddWithValue("@id", cropId));
    }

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
    // Phase 2: Harvest Logs
    // =========================================================================

    public List<HarvestLog> GetHarvestLogs() => _settings.IsLocalMode
        ? _localStore.GetHarvestLogs()
        : QueryList(
            """
            SELECT h.harvest_id, h.crop_id,
                   CASE WHEN c.variety = '' THEN c.crop_name ELSE CONCAT(c.crop_name, ' (', c.variety, ')') END AS crop_name,
                   p.plot_name,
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
        if (_settings.IsLocalMode)
        {
            _localStore.AddHarvestLog(log);
            return;
        }

        ExecuteNonQuery(
            """
            INSERT INTO harvest_logs (crop_id, harvest_date, quantity_kg, quality_grade, notes)
            VALUES (@crop_id, @harvest_date, @quantity_kg, @quality_grade, @notes);
            """,
            cmd => BindHarvest(cmd, log));
    }

    public void UpdateHarvestLog(HarvestLog log)
    {
        if (_settings.IsLocalMode)
        {
            _localStore.UpdateHarvestLog(log);
            return;
        }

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

    public void DeleteHarvestLog(int harvestId)
    {
        if (_settings.IsLocalMode)
        {
            _localStore.DeleteHarvestLog(harvestId);
            return;
        }

        ExecuteNonQuery("DELETE FROM harvest_logs WHERE harvest_id = @id;", cmd => cmd.Parameters.AddWithValue("@id", harvestId));
    }

    private static void BindHarvest(MySqlCommand cmd, HarvestLog h)
    {
        cmd.Parameters.AddWithValue("@crop_id", h.CropId);
        cmd.Parameters.AddWithValue("@harvest_date", h.HarvestDate.Date);
        cmd.Parameters.AddWithValue("@quantity_kg", h.QuantityKg);
        cmd.Parameters.AddWithValue("@quality_grade", h.QualityGrade.Trim());
        cmd.Parameters.AddWithValue("@notes", h.Notes.Trim());
    }

    // =========================================================================
    // Phase 3A: Expenses
    // =========================================================================

    public List<Expense> GetExpenses() => _settings.IsLocalMode
        ? _localStore.GetExpenses()
        : QueryList(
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
        if (_settings.IsLocalMode)
        {
            _localStore.AddExpense(expense);
            return;
        }

        ExecuteNonQuery(
            """
            INSERT INTO expenses (plot_id, crop_id, expense_date, category, description, amount)
            VALUES (@plot_id, @crop_id, @expense_date, @category, @description, @amount);
            """,
            cmd => BindExpense(cmd, expense));
    }

    public void UpdateExpense(Expense expense)
    {
        if (_settings.IsLocalMode)
        {
            _localStore.UpdateExpense(expense);
            return;
        }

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

    public void DeleteExpense(int expenseId)
    {
        if (_settings.IsLocalMode)
        {
            _localStore.DeleteExpense(expenseId);
            return;
        }

        ExecuteNonQuery("DELETE FROM expenses WHERE expense_id = @id;", cmd => cmd.Parameters.AddWithValue("@id", expenseId));
    }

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
    // Phase 3B: Stock In & Stock Out (Packing Facility / Area)
    // =========================================================================

    public List<StockMovement> GetStockMovements() => _settings.IsLocalMode
        ? _localStore.GetStockMovements()
        : QueryList(
            """
            SELECT m.movement_id, m.movement_date, m.movement_type, m.packing_facility,
                   m.item_category, m.item_name, m.crop_id, COALESCE(c.crop_name, '') AS crop_name,
                   m.harvest_id, m.party_name, m.quantity, m.unit, m.unit_price, m.total_value, m.notes
            FROM stock_movements m
            LEFT JOIN crops c ON c.crop_id = m.crop_id
            ORDER BY m.movement_date DESC, m.movement_id DESC;
            """,
            r => new StockMovement
            {
                MovementId = r.GetInt32("movement_id"),
                MovementDate = r.GetDateTime("movement_date"),
                MovementType = r.GetString("movement_type"),
                PackingFacility = ReadSafeString(r, "packing_facility"),
                ItemCategory = ReadSafeString(r, "item_category"),
                ItemName = ReadSafeString(r, "item_name"),
                CropId = ReadNullableInt(r, "crop_id"),
                CropName = ReadSafeString(r, "crop_name"),
                HarvestId = ReadNullableInt(r, "harvest_id"),
                PartyName = ReadSafeString(r, "party_name"),
                Quantity = r.GetDecimal("quantity"),
                Unit = ReadSafeString(r, "unit"),
                UnitPrice = r.GetDecimal("unit_price"),
                TotalValue = r.GetDecimal("total_value"),
                Notes = ReadSafeString(r, "notes")
            });

    public void AddStockMovement(StockMovement movement)
    {
        if (_settings.IsLocalMode)
        {
            _localStore.AddStockMovement(movement);
            return;
        }

        ExecuteNonQuery(
            """
            INSERT INTO stock_movements
                (movement_date, movement_type, packing_facility, item_category, item_name,
                 crop_id, harvest_id, party_name, quantity, unit, unit_price, notes)
            VALUES
                (@movement_date, @movement_type, @packing_facility, @item_category, @item_name,
                 @crop_id, @harvest_id, @party_name, @quantity, @unit, @unit_price, @notes);
            """,
            cmd => BindStockMovement(cmd, movement));
    }

    public void UpdateStockMovement(StockMovement movement)
    {
        if (_settings.IsLocalMode)
        {
            _localStore.UpdateStockMovement(movement);
            return;
        }

        ExecuteNonQuery(
            """
            UPDATE stock_movements
            SET movement_date = @movement_date,
                movement_type = @movement_type,
                packing_facility = @packing_facility,
                item_category = @item_category,
                item_name = @item_name,
                crop_id = @crop_id,
                harvest_id = @harvest_id,
                party_name = @party_name,
                quantity = @quantity,
                unit = @unit,
                unit_price = @unit_price,
                notes = @notes
            WHERE movement_id = @movement_id;
            """,
            cmd =>
            {
                cmd.Parameters.AddWithValue("@movement_id", movement.MovementId);
                BindStockMovement(cmd, movement);
            });
    }

    public void DeleteStockMovement(int movementId)
    {
        if (_settings.IsLocalMode)
        {
            _localStore.DeleteStockMovement(movementId);
            return;
        }

        ExecuteNonQuery("DELETE FROM stock_movements WHERE movement_id = @id;", cmd => cmd.Parameters.AddWithValue("@id", movementId));
    }

    private static void BindStockMovement(MySqlCommand cmd, StockMovement m)
    {
        cmd.Parameters.AddWithValue("@movement_date", m.MovementDate.Date);
        cmd.Parameters.AddWithValue("@movement_type", m.MovementType.Trim());
        cmd.Parameters.AddWithValue("@packing_facility", m.PackingFacility.Trim());
        cmd.Parameters.AddWithValue("@item_category", m.ItemCategory.Trim());
        cmd.Parameters.AddWithValue("@item_name", m.ItemName.Trim());
        cmd.Parameters.AddWithValue("@crop_id", m.CropId.HasValue ? m.CropId.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@harvest_id", m.HarvestId.HasValue ? m.HarvestId.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@party_name", m.PartyName.Trim());
        cmd.Parameters.AddWithValue("@quantity", m.Quantity);
        cmd.Parameters.AddWithValue("@unit", m.Unit.Trim());
        cmd.Parameters.AddWithValue("@unit_price", m.UnitPrice);
        cmd.Parameters.AddWithValue("@notes", m.Notes.Trim());
    }

    // =========================================================================
    // Phase 4A: Inventory (with Packing Facility & Estimated Sales)
    // =========================================================================

    public List<InventoryItem> GetInventoryItems() => _settings.IsLocalMode
        ? _localStore.GetInventoryItems()
        : QueryList(
            """
            SELECT item_id, item_name, category, packing_facility, quantity, unit,
                   unit_price, reorder_level, last_updated, notes
            FROM inventory_items
            ORDER BY item_name;
            """,
            r => new InventoryItem
            {
                ItemId = r.GetInt32("item_id"),
                ItemName = r.GetString("item_name"),
                Category = r.GetString("category"),
                PackingFacility = ReadSafeString(r, "packing_facility"),
                Quantity = r.GetDecimal("quantity"),
                Unit = r.GetString("unit"),
                UnitPrice = r.GetDecimal("unit_price"),
                ReorderLevel = r.GetDecimal("reorder_level"),
                LastUpdated = r.GetDateTime("last_updated"),
                Notes = ReadSafeString(r, "notes")
            });

    public void AddInventoryItem(InventoryItem item)
    {
        if (_settings.IsLocalMode)
        {
            _localStore.AddInventoryItem(item);
            return;
        }

        ExecuteNonQuery(
            """
            INSERT INTO inventory_items (item_name, category, packing_facility, quantity, unit, unit_price, reorder_level, notes)
            VALUES (@item_name, @category, @packing_facility, @quantity, @unit, @unit_price, @reorder_level, @notes);
            """,
            cmd => BindInventory(cmd, item));
    }

    public void UpdateInventoryItem(InventoryItem item)
    {
        if (_settings.IsLocalMode)
        {
            _localStore.UpdateInventoryItem(item);
            return;
        }

        ExecuteNonQuery(
            """
            UPDATE inventory_items
            SET item_name = @item_name,
                category = @category,
                packing_facility = @packing_facility,
                quantity = @quantity,
                unit = @unit,
                unit_price = @unit_price,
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
        if (_settings.IsLocalMode)
        {
            _localStore.AdjustInventoryQuantity(itemId, delta);
            return;
        }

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

    public void DeleteInventoryItem(int itemId)
    {
        if (_settings.IsLocalMode)
        {
            _localStore.DeleteInventoryItem(itemId);
            return;
        }

        ExecuteNonQuery("DELETE FROM inventory_items WHERE item_id = @id;", cmd => cmd.Parameters.AddWithValue("@id", itemId));
    }

    private static void BindInventory(MySqlCommand cmd, InventoryItem i)
    {
        cmd.Parameters.AddWithValue("@item_name", i.ItemName.Trim());
        cmd.Parameters.AddWithValue("@category", i.Category.Trim());
        cmd.Parameters.AddWithValue("@packing_facility", i.PackingFacility.Trim());
        cmd.Parameters.AddWithValue("@quantity", i.Quantity);
        cmd.Parameters.AddWithValue("@unit", i.Unit.Trim());
        cmd.Parameters.AddWithValue("@unit_price", i.UnitPrice);
        cmd.Parameters.AddWithValue("@reorder_level", i.ReorderLevel);
        cmd.Parameters.AddWithValue("@notes", i.Notes.Trim());
    }

    // =========================================================================
    // Phase 4B: Bill of Materials (BoM)
    // =========================================================================

    public List<BomItem> GetBomItems() => _settings.IsLocalMode
        ? _localStore.GetBomItems()
        : QueryList(
            """
            SELECT b.bom_id, b.pack_product_name, b.component_name,
                   b.inventory_item_id, COALESCE(i.item_name, '') AS inventory_item_name,
                   b.packing_facility, b.qty_per_box, b.unit, b.unit_cost, b.notes
            FROM bom_items b
            LEFT JOIN inventory_items i ON i.item_id = b.inventory_item_id
            ORDER BY b.pack_product_name, b.bom_id;
            """,
            r => new BomItem
            {
                BomId = r.GetInt32("bom_id"),
                PackProductName = r.GetString("pack_product_name"),
                ComponentName = r.GetString("component_name"),
                InventoryItemId = ReadNullableInt(r, "inventory_item_id"),
                InventoryItemName = ReadSafeString(r, "inventory_item_name"),
                PackingFacility = ReadSafeString(r, "packing_facility"),
                QtyPerBox = r.GetDecimal("qty_per_box"),
                Unit = ReadSafeString(r, "unit"),
                UnitCost = r.GetDecimal("unit_cost"),
                Notes = ReadSafeString(r, "notes")
            });

    public void AddBomItem(BomItem item)
    {
        if (_settings.IsLocalMode)
        {
            _localStore.AddBomItem(item);
            return;
        }

        ExecuteNonQuery(
            """
            INSERT INTO bom_items
                (pack_product_name, component_name, inventory_item_id, packing_facility, qty_per_box, unit, unit_cost, notes)
            VALUES
                (@pack_product_name, @component_name, @inventory_item_id, @packing_facility, @qty_per_box, @unit, @unit_cost, @notes);
            """,
            cmd => BindBom(cmd, item));
    }

    public void UpdateBomItem(BomItem item)
    {
        if (_settings.IsLocalMode)
        {
            _localStore.UpdateBomItem(item);
            return;
        }

        ExecuteNonQuery(
            """
            UPDATE bom_items
            SET pack_product_name = @pack_product_name,
                component_name = @component_name,
                inventory_item_id = @inventory_item_id,
                packing_facility = @packing_facility,
                qty_per_box = @qty_per_box,
                unit = @unit,
                unit_cost = @unit_cost,
                notes = @notes
            WHERE bom_id = @bom_id;
            """,
            cmd =>
            {
                cmd.Parameters.AddWithValue("@bom_id", item.BomId);
                BindBom(cmd, item);
            });
    }

    public void DeleteBomItem(int bomId)
    {
        if (_settings.IsLocalMode)
        {
            _localStore.DeleteBomItem(bomId);
            return;
        }

        ExecuteNonQuery("DELETE FROM bom_items WHERE bom_id = @id;", cmd => cmd.Parameters.AddWithValue("@id", bomId));
    }

    /// <summary>
    /// Consumes linked BoM materials (Packaging Boxes, EPE Foam, PE Liner Bag, Banana) from inventory
    /// for the requested number of packed boxes and logs a Stock In movement at the Packing Facility.
    /// </summary>
    public void ConsumeBomAndPack(string packProductName, int boxCount, string packingFacility, decimal packedBoxUnitPrice)
    {
        if (boxCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(boxCount), "Box count must be greater than zero.");
        }

        var bomLines = GetBomItems()
            .Where(b => string.Equals(b.PackProductName, packProductName, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (bomLines.Count == 0)
        {
            throw new InvalidOperationException($"No Bill of Materials components found for '{packProductName}'.");
        }

        var inventory = GetInventoryItems().ToDictionary(i => i.ItemId);
        foreach (var line in bomLines)
        {
            if (!line.InventoryItemId.HasValue || !inventory.TryGetValue(line.InventoryItemId.Value, out var inv))
            {
                throw new InvalidOperationException(
                    $"BoM component '{line.ComponentName}' is not linked to an inventory item.");
            }

            decimal required = line.QtyPerBox * boxCount;
            if (inv.Quantity < required)
            {
                throw new InvalidOperationException(
                    $"Insufficient '{inv.ItemName}': need {required:N2} {line.Unit}, available {inv.Quantity:N2} {inv.Unit}.");
            }
        }

        foreach (var line in bomLines)
        {
            decimal required = line.QtyPerBox * boxCount;
            AdjustInventoryQuantity(line.InventoryItemId!.Value, -required);
        }

        AddStockMovement(new StockMovement
        {
            MovementDate = DateTime.Today,
            MovementType = "Stock In",
            PackingFacility = packingFacility,
            ItemCategory = "Packed Bananas",
            ItemName = packProductName,
            PartyName = "Packing Line (BoM Consumption)",
            Quantity = boxCount,
            Unit = "boxes",
            UnitPrice = packedBoxUnitPrice,
            TotalValue = Math.Round(boxCount * packedBoxUnitPrice, 2),
            Notes = $"Packed {boxCount} boxes using BoM ({bomLines.Count} components)"
        });
    }

    private static void BindBom(MySqlCommand cmd, BomItem b)
    {
        cmd.Parameters.AddWithValue("@pack_product_name", b.PackProductName.Trim());
        cmd.Parameters.AddWithValue("@component_name", b.ComponentName.Trim());
        cmd.Parameters.AddWithValue("@inventory_item_id", b.InventoryItemId.HasValue ? b.InventoryItemId.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@packing_facility", b.PackingFacility.Trim());
        cmd.Parameters.AddWithValue("@qty_per_box", b.QtyPerBox);
        cmd.Parameters.AddWithValue("@unit", b.Unit.Trim());
        cmd.Parameters.AddWithValue("@unit_cost", b.UnitCost);
        cmd.Parameters.AddWithValue("@notes", b.Notes.Trim());
    }
}
