using System.Text.Json;
using FarmersProductionSystem.Models;

namespace FarmersProductionSystem.Data;

/// <summary>
/// Zero-configuration local file database store (JSON-backed) so the Banana Plantation system
/// works immediately offline without requiring an external database server.
/// </summary>
public sealed class LocalDatabaseStore
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private readonly object _sync = new();
    private string _filePath;

    public LocalDatabaseStore(string filePath)
    {
        _filePath = filePath;
    }

    public string FilePath => _filePath;

    public void UpdateFilePath(string filePath)
    {
        lock (_sync)
        {
            _filePath = filePath;
        }
    }

    public void InitializeIfMissing(bool forceReseed = false)
    {
        lock (_sync)
        {
            if (forceReseed || !File.Exists(_filePath))
            {
                var seed = BananaSeedData.CreateDefaultSnapshot();
                SaveSnapshot(seed);
            }
        }
    }

    private LocalDatabaseSnapshot LoadSnapshot()
    {
        if (!File.Exists(_filePath))
        {
            var seed = BananaSeedData.CreateDefaultSnapshot();
            SaveSnapshot(seed);
            return seed;
        }

        string json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<LocalDatabaseSnapshot>(json) ?? BananaSeedData.CreateDefaultSnapshot();
    }

    private void SaveSnapshot(LocalDatabaseSnapshot snapshot)
    {
        string? dir = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrWhiteSpace(dir))
        {
            Directory.CreateDirectory(dir);
        }

        string json = JsonSerializer.Serialize(snapshot, JsonOptions);
        File.WriteAllText(_filePath, json);
    }

    private static int NextId(IEnumerable<int> existingIds) =>
        existingIds.Any() ? existingIds.Max() + 1 : 1;

    // =========================================================================
    // Phase 1A: Plots
    // =========================================================================

    public List<Plot> GetPlots()
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            return db.Plots.OrderBy(p => p.PlotName).ToList();
        }
    }

    public void AddPlot(Plot plot)
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            db.Plots.Add(new Plot
            {
                PlotId = NextId(db.Plots.Select(p => p.PlotId)),
                PlotName = plot.PlotName.Trim(),
                Location = plot.Location.Trim(),
                AreaHectares = plot.AreaHectares,
                SoilType = plot.SoilType.Trim(),
                Notes = plot.Notes.Trim(),
                CreatedAt = DateTime.Now
            });
            SaveSnapshot(db);
        }
    }

    public void UpdatePlot(Plot plot)
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            var existing = db.Plots.FirstOrDefault(p => p.PlotId == plot.PlotId)
                ?? throw new InvalidOperationException($"Plot #{plot.PlotId} not found.");
            existing.PlotName = plot.PlotName.Trim();
            existing.Location = plot.Location.Trim();
            existing.AreaHectares = plot.AreaHectares;
            existing.SoilType = plot.SoilType.Trim();
            existing.Notes = plot.Notes.Trim();
            SaveSnapshot(db);
        }
    }

    public void DeletePlot(int plotId)
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            if (db.Crops.Any(c => c.PlotId == plotId))
            {
                throw new InvalidOperationException("Cannot delete plot because banana crop plantings still reference it.");
            }
            db.Plots.RemoveAll(p => p.PlotId == plotId);
            foreach (var e in db.Expenses.Where(x => x.PlotId == plotId))
            {
                e.PlotId = null;
                e.PlotName = "";
            }
            SaveSnapshot(db);
        }
    }

    // =========================================================================
    // Phase 1B: Banana Crops
    // =========================================================================

    public List<Crop> GetCrops()
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            var plotNames = db.Plots.ToDictionary(p => p.PlotId, p => p.PlotName);
            return db.Crops
                .Select(c =>
                {
                    c.PlotName = plotNames.GetValueOrDefault(c.PlotId, c.PlotName);
                    return c;
                })
                .OrderByDescending(c => c.PlantedDate)
                .ThenByDescending(c => c.CropId)
                .ToList();
        }
    }

    public void AddCrop(Crop crop)
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            var plot = db.Plots.FirstOrDefault(p => p.PlotId == crop.PlotId)
                ?? throw new InvalidOperationException("Selected plot does not exist.");

            db.Crops.Add(new Crop
            {
                CropId = NextId(db.Crops.Select(c => c.CropId)),
                PlotId = crop.PlotId,
                PlotName = plot.PlotName,
                CropName = crop.CropName.Trim(),
                Variety = crop.Variety.Trim(),
                PlantedDate = crop.PlantedDate.Date,
                ExpectedHarvestDate = crop.ExpectedHarvestDate?.Date,
                Status = crop.Status,
                Notes = crop.Notes.Trim()
            });
            SaveSnapshot(db);
        }
    }

    public void UpdateCrop(Crop crop)
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            var existing = db.Crops.FirstOrDefault(c => c.CropId == crop.CropId)
                ?? throw new InvalidOperationException($"Crop #{crop.CropId} not found.");
            var plot = db.Plots.FirstOrDefault(p => p.PlotId == crop.PlotId)
                ?? throw new InvalidOperationException("Selected plot does not exist.");

            existing.PlotId = crop.PlotId;
            existing.PlotName = plot.PlotName;
            existing.CropName = crop.CropName.Trim();
            existing.Variety = crop.Variety.Trim();
            existing.PlantedDate = crop.PlantedDate.Date;
            existing.ExpectedHarvestDate = crop.ExpectedHarvestDate?.Date;
            existing.Status = crop.Status;
            existing.Notes = crop.Notes.Trim();
            SaveSnapshot(db);
        }
    }

    public void DeleteCrop(int cropId)
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            if (db.HarvestLogs.Any(h => h.CropId == cropId))
            {
                throw new InvalidOperationException("Cannot delete crop planting because harvest logs still reference it.");
            }
            db.Crops.RemoveAll(c => c.CropId == cropId);
            foreach (var e in db.Expenses.Where(x => x.CropId == cropId))
            {
                e.CropId = null;
                e.CropName = "";
            }
            foreach (var m in db.StockMovements.Where(x => x.CropId == cropId))
            {
                m.CropId = null;
                m.CropName = "";
            }
            SaveSnapshot(db);
        }
    }

    // =========================================================================
    // Phase 2: Harvest Logs
    // =========================================================================

    public List<HarvestLog> GetHarvestLogs()
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            var plotNames = db.Plots.ToDictionary(p => p.PlotId, p => p.PlotName);
            var crops = db.Crops.ToDictionary(c => c.CropId);
            return db.HarvestLogs
                .Select(h =>
                {
                    if (crops.TryGetValue(h.CropId, out var c))
                    {
                        h.CropName = string.IsNullOrWhiteSpace(c.Variety) ? c.CropName : $"{c.CropName} ({c.Variety})";
                        h.PlotName = plotNames.GetValueOrDefault(c.PlotId, c.PlotName);
                    }
                    return h;
                })
                .OrderByDescending(h => h.HarvestDate)
                .ThenByDescending(h => h.HarvestId)
                .ToList();
        }
    }

    public void AddHarvestLog(HarvestLog log)
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            var crop = db.Crops.FirstOrDefault(c => c.CropId == log.CropId)
                ?? throw new InvalidOperationException("Selected banana crop does not exist.");
            string plotName = db.Plots.FirstOrDefault(p => p.PlotId == crop.PlotId)?.PlotName ?? crop.PlotName;

            db.HarvestLogs.Add(new HarvestLog
            {
                HarvestId = NextId(db.HarvestLogs.Select(h => h.HarvestId)),
                CropId = log.CropId,
                CropName = crop.CropName,
                PlotName = plotName,
                HarvestDate = log.HarvestDate.Date,
                QuantityKg = log.QuantityKg,
                QualityGrade = log.QualityGrade.Trim(),
                Notes = log.Notes.Trim()
            });
            SaveSnapshot(db);
        }
    }

    public void UpdateHarvestLog(HarvestLog log)
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            var existing = db.HarvestLogs.FirstOrDefault(h => h.HarvestId == log.HarvestId)
                ?? throw new InvalidOperationException($"Harvest #{log.HarvestId} not found.");
            var crop = db.Crops.FirstOrDefault(c => c.CropId == log.CropId)
                ?? throw new InvalidOperationException("Selected banana crop does not exist.");
            string plotName = db.Plots.FirstOrDefault(p => p.PlotId == crop.PlotId)?.PlotName ?? crop.PlotName;

            existing.CropId = log.CropId;
            existing.CropName = crop.CropName;
            existing.PlotName = plotName;
            existing.HarvestDate = log.HarvestDate.Date;
            existing.QuantityKg = log.QuantityKg;
            existing.QualityGrade = log.QualityGrade.Trim();
            existing.Notes = log.Notes.Trim();
            SaveSnapshot(db);
        }
    }

    public void DeleteHarvestLog(int harvestId)
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            db.HarvestLogs.RemoveAll(h => h.HarvestId == harvestId);
            foreach (var m in db.StockMovements.Where(x => x.HarvestId == harvestId))
            {
                m.HarvestId = null;
            }
            SaveSnapshot(db);
        }
    }

    // =========================================================================
    // Phase 3A: Expenses
    // =========================================================================

    public List<Expense> GetExpenses()
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            var plotNames = db.Plots.ToDictionary(p => p.PlotId, p => p.PlotName);
            var cropNames = db.Crops.ToDictionary(c => c.CropId, c => c.DisplayLabel);
            return db.Expenses
                .Select(e =>
                {
                    e.PlotName = e.PlotId.HasValue ? plotNames.GetValueOrDefault(e.PlotId.Value, e.PlotName) : "";
                    e.CropName = e.CropId.HasValue ? cropNames.GetValueOrDefault(e.CropId.Value, e.CropName) : "";
                    return e;
                })
                .OrderByDescending(e => e.ExpenseDate)
                .ThenByDescending(e => e.ExpenseId)
                .ToList();
        }
    }

    public void AddExpense(Expense expense)
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            db.Expenses.Add(new Expense
            {
                ExpenseId = NextId(db.Expenses.Select(e => e.ExpenseId)),
                PlotId = expense.PlotId,
                PlotName = expense.PlotId.HasValue
                    ? db.Plots.FirstOrDefault(p => p.PlotId == expense.PlotId.Value)?.PlotName ?? ""
                    : "",
                CropId = expense.CropId,
                CropName = expense.CropId.HasValue
                    ? db.Crops.FirstOrDefault(c => c.CropId == expense.CropId.Value)?.DisplayLabel ?? ""
                    : "",
                ExpenseDate = expense.ExpenseDate.Date,
                Category = expense.Category.Trim(),
                Description = expense.Description.Trim(),
                Amount = expense.Amount
            });
            SaveSnapshot(db);
        }
    }

    public void UpdateExpense(Expense expense)
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            var existing = db.Expenses.FirstOrDefault(e => e.ExpenseId == expense.ExpenseId)
                ?? throw new InvalidOperationException($"Expense #{expense.ExpenseId} not found.");
            existing.PlotId = expense.PlotId;
            existing.PlotName = expense.PlotId.HasValue
                ? db.Plots.FirstOrDefault(p => p.PlotId == expense.PlotId.Value)?.PlotName ?? ""
                : "";
            existing.CropId = expense.CropId;
            existing.CropName = expense.CropId.HasValue
                ? db.Crops.FirstOrDefault(c => c.CropId == expense.CropId.Value)?.DisplayLabel ?? ""
                : "";
            existing.ExpenseDate = expense.ExpenseDate.Date;
            existing.Category = expense.Category.Trim();
            existing.Description = expense.Description.Trim();
            existing.Amount = expense.Amount;
            SaveSnapshot(db);
        }
    }

    public void DeleteExpense(int expenseId)
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            db.Expenses.RemoveAll(e => e.ExpenseId == expenseId);
            SaveSnapshot(db);
        }
    }

    // =========================================================================
    // Phase 3B: Stock In & Stock Out (with Packing Facility / Area)
    // =========================================================================

    public List<StockMovement> GetStockMovements()
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            var cropNames = db.Crops.ToDictionary(c => c.CropId, c => c.DisplayLabel);
            return db.StockMovements
                .Select(m =>
                {
                    m.CropName = m.CropId.HasValue ? cropNames.GetValueOrDefault(m.CropId.Value, m.CropName) : "";
                    if (m.TotalValue <= 0m)
                    {
                        m.TotalValue = Math.Round(m.Quantity * m.UnitPrice, 2);
                    }
                    return m;
                })
                .OrderByDescending(m => m.MovementDate)
                .ThenByDescending(m => m.MovementId)
                .ToList();
        }
    }

    public void AddStockMovement(StockMovement movement)
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            db.StockMovements.Add(new StockMovement
            {
                MovementId = NextId(db.StockMovements.Select(m => m.MovementId)),
                MovementDate = movement.MovementDate.Date,
                MovementType = movement.MovementType.Trim(),
                PackingFacility = movement.PackingFacility.Trim(),
                ItemCategory = movement.ItemCategory.Trim(),
                ItemName = movement.ItemName.Trim(),
                CropId = movement.CropId,
                CropName = movement.CropId.HasValue
                    ? db.Crops.FirstOrDefault(c => c.CropId == movement.CropId.Value)?.DisplayLabel ?? ""
                    : "",
                HarvestId = movement.HarvestId,
                PartyName = movement.PartyName.Trim(),
                Quantity = movement.Quantity,
                Unit = movement.Unit.Trim(),
                UnitPrice = movement.UnitPrice,
                TotalValue = Math.Round(movement.Quantity * movement.UnitPrice, 2),
                Notes = movement.Notes.Trim()
            });
            SaveSnapshot(db);
        }
    }

    public void UpdateStockMovement(StockMovement movement)
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            var existing = db.StockMovements.FirstOrDefault(m => m.MovementId == movement.MovementId)
                ?? throw new InvalidOperationException($"Stock Movement #{movement.MovementId} not found.");
            existing.MovementDate = movement.MovementDate.Date;
            existing.MovementType = movement.MovementType.Trim();
            existing.PackingFacility = movement.PackingFacility.Trim();
            existing.ItemCategory = movement.ItemCategory.Trim();
            existing.ItemName = movement.ItemName.Trim();
            existing.CropId = movement.CropId;
            existing.CropName = movement.CropId.HasValue
                ? db.Crops.FirstOrDefault(c => c.CropId == movement.CropId.Value)?.DisplayLabel ?? ""
                : "";
            existing.HarvestId = movement.HarvestId;
            existing.PartyName = movement.PartyName.Trim();
            existing.Quantity = movement.Quantity;
            existing.Unit = movement.Unit.Trim();
            existing.UnitPrice = movement.UnitPrice;
            existing.TotalValue = Math.Round(movement.Quantity * movement.UnitPrice, 2);
            existing.Notes = movement.Notes.Trim();
            SaveSnapshot(db);
        }
    }

    public void DeleteStockMovement(int movementId)
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            db.StockMovements.RemoveAll(m => m.MovementId == movementId);
            SaveSnapshot(db);
        }
    }

    // =========================================================================
    // Phase 4A: Inventory (with Estimated Sales)
    // =========================================================================

    public List<InventoryItem> GetInventoryItems()
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            return db.InventoryItems.OrderBy(i => i.ItemName).ToList();
        }
    }

    public void AddInventoryItem(InventoryItem item)
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            db.InventoryItems.Add(new InventoryItem
            {
                ItemId = NextId(db.InventoryItems.Select(i => i.ItemId)),
                ItemName = item.ItemName.Trim(),
                Category = item.Category.Trim(),
                PackingFacility = item.PackingFacility.Trim(),
                Quantity = item.Quantity,
                Unit = item.Unit.Trim(),
                UnitPrice = item.UnitPrice,
                ReorderLevel = item.ReorderLevel,
                LastUpdated = DateTime.Now,
                Notes = item.Notes.Trim()
            });
            SaveSnapshot(db);
        }
    }

    public void UpdateInventoryItem(InventoryItem item)
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            var existing = db.InventoryItems.FirstOrDefault(i => i.ItemId == item.ItemId)
                ?? throw new InvalidOperationException($"Inventory item #{item.ItemId} not found.");
            existing.ItemName = item.ItemName.Trim();
            existing.Category = item.Category.Trim();
            existing.PackingFacility = item.PackingFacility.Trim();
            existing.Quantity = item.Quantity;
            existing.Unit = item.Unit.Trim();
            existing.UnitPrice = item.UnitPrice;
            existing.ReorderLevel = item.ReorderLevel;
            existing.LastUpdated = DateTime.Now;
            existing.Notes = item.Notes.Trim();
            SaveSnapshot(db);
        }
    }

    public void AdjustInventoryQuantity(int itemId, decimal delta)
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            var existing = db.InventoryItems.FirstOrDefault(i => i.ItemId == itemId)
                ?? throw new InvalidOperationException($"Inventory item #{itemId} not found.");
            existing.Quantity = Math.Max(0m, existing.Quantity + delta);
            existing.LastUpdated = DateTime.Now;
            SaveSnapshot(db);
        }
    }

    public void DeleteInventoryItem(int itemId)
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            db.InventoryItems.RemoveAll(i => i.ItemId == itemId);
            foreach (var b in db.BomItems.Where(x => x.InventoryItemId == itemId))
            {
                b.InventoryItemId = null;
                b.InventoryItemName = "";
            }
            SaveSnapshot(db);
        }
    }

    // =========================================================================
    // Phase 4B: Bill of Materials (BoM)
    // =========================================================================

    public List<BomItem> GetBomItems()
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            var invNames = db.InventoryItems.ToDictionary(i => i.ItemId, i => i.ItemName);
            return db.BomItems
                .Select(b =>
                {
                    if (b.InventoryItemId.HasValue)
                    {
                        b.InventoryItemName = invNames.GetValueOrDefault(b.InventoryItemId.Value, b.InventoryItemName);
                    }
                    return b;
                })
                .OrderBy(b => b.PackProductName)
                .ThenBy(b => b.BomId)
                .ToList();
        }
    }

    public void AddBomItem(BomItem item)
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            db.BomItems.Add(new BomItem
            {
                BomId = NextId(db.BomItems.Select(b => b.BomId)),
                PackProductName = item.PackProductName.Trim(),
                ComponentName = item.ComponentName.Trim(),
                InventoryItemId = item.InventoryItemId,
                InventoryItemName = item.InventoryItemId.HasValue
                    ? db.InventoryItems.FirstOrDefault(i => i.ItemId == item.InventoryItemId.Value)?.ItemName ?? ""
                    : "",
                PackingFacility = item.PackingFacility.Trim(),
                QtyPerBox = item.QtyPerBox,
                Unit = item.Unit.Trim(),
                UnitCost = item.UnitCost,
                Notes = item.Notes.Trim()
            });
            SaveSnapshot(db);
        }
    }

    public void UpdateBomItem(BomItem item)
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            var existing = db.BomItems.FirstOrDefault(b => b.BomId == item.BomId)
                ?? throw new InvalidOperationException($"BoM item #{item.BomId} not found.");
            existing.PackProductName = item.PackProductName.Trim();
            existing.ComponentName = item.ComponentName.Trim();
            existing.InventoryItemId = item.InventoryItemId;
            existing.InventoryItemName = item.InventoryItemId.HasValue
                ? db.InventoryItems.FirstOrDefault(i => i.ItemId == item.InventoryItemId.Value)?.ItemName ?? ""
                : "";
            existing.PackingFacility = item.PackingFacility.Trim();
            existing.QtyPerBox = item.QtyPerBox;
            existing.Unit = item.Unit.Trim();
            existing.UnitCost = item.UnitCost;
            existing.Notes = item.Notes.Trim();
            SaveSnapshot(db);
        }
    }

    public void DeleteBomItem(int bomId)
    {
        lock (_sync)
        {
            var db = LoadSnapshot();
            db.BomItems.RemoveAll(b => b.BomId == bomId);
            SaveSnapshot(db);
        }
    }
}
