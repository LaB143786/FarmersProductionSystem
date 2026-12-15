namespace FarmersProductionSystem.Models;

/// <summary>
/// Database connection and local storage settings.
/// Supports zero-config Local File Database (default) or MySQL Workbench Server.
/// </summary>
public sealed class DbSettings
{
    public string StorageMode { get; set; } = "Local";
    public string LocalDatabasePath { get; set; } = "";
    public string Host { get; set; } = "localhost";
    public uint Port { get; set; } = 3306;
    public string Database { get; set; } = "banana_plantation_db";
    public string Username { get; set; } = "root";
    public string Password { get; set; } = "";

    public bool IsLocalMode => !string.Equals(StorageMode, "MySQL", StringComparison.OrdinalIgnoreCase);
}

/// <summary>
/// Phase 1A: Represents a banana plantation block or plot.
/// </summary>
public sealed class Plot
{
    public int PlotId { get; set; }
    public string PlotName { get; set; } = "";
    public string Location { get; set; } = "";
    public decimal AreaHectares { get; set; }
    public string SoilType { get; set; } = "";
    public string Notes { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public override string ToString() => $"{PlotName} ({AreaHectares:0.##} ha)";
}

/// <summary>
/// Phase 1B: Represents a banana crop planting on a plantation plot.
/// </summary>
public sealed class Crop
{
    public int CropId { get; set; }
    public int PlotId { get; set; }
    public string PlotName { get; set; } = "";
    public string CropName { get; set; } = "Banana";
    public string Variety { get; set; } = "Cavendish (Grand Nain)";
    public DateTime PlantedDate { get; set; } = DateTime.Today;
    public DateTime? ExpectedHarvestDate { get; set; }
    public string Status { get; set; } = "Growing";
    public string Notes { get; set; } = "";

    public string DisplayLabel => string.IsNullOrWhiteSpace(Variety)
        ? $"{CropName} - {PlotName}"
        : $"{CropName} ({Variety}) - {PlotName}";

    public override string ToString() => DisplayLabel;
}

/// <summary>
/// Phase 2: Represents a banana harvest production log.
/// </summary>
public sealed class HarvestLog
{
    public int HarvestId { get; set; }
    public int CropId { get; set; }
    public string CropName { get; set; } = "";
    public string PlotName { get; set; } = "";
    public DateTime HarvestDate { get; set; } = DateTime.Today;
    public decimal QuantityKg { get; set; }
    public string QualityGrade { get; set; } = "Class A (Export)";
    public string Notes { get; set; } = "";

    public override string ToString() =>
        $"#{HarvestId} {CropName} ({QuantityKg:N2} kg on {HarvestDate:yyyy-MM-dd})";
}

/// <summary>
/// Phase 3A: Represents a banana plantation or packing house expense entry.
/// </summary>
public sealed class Expense
{
    public int ExpenseId { get; set; }
    public int? PlotId { get; set; }
    public string PlotName { get; set; } = "";
    public int? CropId { get; set; }
    public string CropName { get; set; } = "";
    public DateTime ExpenseDate { get; set; } = DateTime.Today;
    public string Category { get; set; } = "Fertilizer";
    public string Description { get; set; } = "";
    public decimal Amount { get; set; }
}

/// <summary>
/// Phase 3B: Represents a Stock In or Stock Out transaction at a Packing Facility / Area.
/// Replaces the legacy Sales table to track both incoming stock and outgoing dispatches/sales.
/// </summary>
public sealed class StockMovement
{
    public int MovementId { get; set; }
    public DateTime MovementDate { get; set; } = DateTime.Today;
    public string MovementType { get; set; } = "Stock Out"; // "Stock In" or "Stock Out"
    public string PackingFacility { get; set; } = "Packing House 1 - Main";
    public string ItemCategory { get; set; } = "Packed Bananas";
    public string ItemName { get; set; } = "";
    public int? CropId { get; set; }
    public string CropName { get; set; } = "";
    public int? HarvestId { get; set; }
    public string PartyName { get; set; } = "";
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = "boxes";
    public decimal UnitPrice { get; set; }
    public decimal TotalValue { get; set; }
    public string Notes { get; set; } = "";
}

/// <summary>
/// Phase 4A: Represents a plantation supply, packaging material, or banana stock item in inventory.
/// </summary>
public sealed class InventoryItem
{
    public int ItemId { get; set; }
    public string ItemName { get; set; } = "";
    public string Category { get; set; } = "BoM - Packaging Boxes";
    public string PackingFacility { get; set; } = "Packing House 1 - Main";
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = "pcs";
    public decimal UnitPrice { get; set; }
    public decimal ReorderLevel { get; set; } = 10m;
    public DateTime LastUpdated { get; set; } = DateTime.Now;
    public string Notes { get; set; } = "";

    public decimal EstimatedSalesValue => Math.Round(Quantity * UnitPrice, 2);
    public bool IsLowStock => Quantity <= ReorderLevel;
}

/// <summary>
/// Phase 4B: Represents a Bill of Materials (BoM) component required to pack one box/unit of bananas.
/// Covers Packaging Boxes, EPE foam, Polyethylene (PE) liner bag, and Banana.
/// </summary>
public sealed class BomItem
{
    public int BomId { get; set; }
    public string PackProductName { get; set; } = "Cavendish Export Box (13.5 kg)";
    public string ComponentName { get; set; } = "Packaging Boxes";
    public int? InventoryItemId { get; set; }
    public string InventoryItemName { get; set; } = "";
    public string PackingFacility { get; set; } = "Packing House 1 - Main";
    public decimal QtyPerBox { get; set; } = 1m;
    public string Unit { get; set; } = "pcs";
    public decimal UnitCost { get; set; }
    public string Notes { get; set; } = "";

    public decimal LineCostPerBox => Math.Round(QtyPerBox * UnitCost, 2);
}

/// <summary>
/// Serializable snapshot for the local JSON database file.
/// </summary>
public sealed class LocalDatabaseSnapshot
{
    public List<Plot> Plots { get; set; } = new();
    public List<Crop> Crops { get; set; } = new();
    public List<HarvestLog> HarvestLogs { get; set; } = new();
    public List<Expense> Expenses { get; set; } = new();
    public List<StockMovement> StockMovements { get; set; } = new();
    public List<InventoryItem> InventoryItems { get; set; } = new();
    public List<BomItem> BomItems { get; set; } = new();
}

/// <summary>
/// Auto-computed summary row per banana planting for the Dashboard.
/// </summary>
public sealed class CropProductionSummaryRow
{
    public int CropId { get; set; }
    public string PlotName { get; set; } = "";
    public string CropName { get; set; } = "";
    public string Variety { get; set; } = "";
    public string Status { get; set; } = "";
    public decimal TotalHarvestKg { get; set; }
    public int HarvestCount { get; set; }
    public decimal TotalStockOutValue { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal NetProfit => TotalStockOutValue - TotalExpenses;
}

/// <summary>
/// Auto-computed stock movement and inventory valuation summary per Packing Facility / Area.
/// </summary>
public sealed class PackingFacilitySummaryRow
{
    public string PackingFacility { get; set; } = "";
    public int StockInCount { get; set; }
    public decimal StockInValue { get; set; }
    public int StockOutCount { get; set; }
    public decimal StockOutValue { get; set; }
    public decimal InventoryEstimatedSales { get; set; }
}

/// <summary>
/// Aggregated KPI metrics displayed on the Auto Summary Dashboard.
/// </summary>
public sealed class DashboardSummary
{
    public int TotalPlots { get; set; }
    public decimal TotalHectares { get; set; }
    public int TotalCrops { get; set; }
    public int ActiveGrowingCrops { get; set; }
    public int HarvestedCrops { get; set; }
    public decimal TotalHarvestKg { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal TotalStockInValue { get; set; }
    public decimal TotalStockOutValue { get; set; }
    public decimal NetProfit => TotalStockOutValue - TotalExpenses;
    public decimal TotalInventoryEstimatedSales { get; set; }
    public int LowStockCount { get; set; }
    public int TotalBomComponents { get; set; }
    public IReadOnlyList<CropProductionSummaryRow> CropBreakdown { get; set; } = Array.Empty<CropProductionSummaryRow>();
    public IReadOnlyList<PackingFacilitySummaryRow> FacilityBreakdown { get; set; } = Array.Empty<PackingFacilitySummaryRow>();
}
