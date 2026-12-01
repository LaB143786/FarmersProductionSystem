namespace FarmersProductionSystem.Models;

/// <summary>
/// MySQL connection settings persisted locally for MySQL Workbench integration.
/// </summary>
public sealed class DbSettings
{
    public string Host { get; set; } = "localhost";
    public uint Port { get; set; } = 3306;
    public string Database { get; set; } = "farmers_production_db";
    public string Username { get; set; } = "root";
    public string Password { get; set; } = "";
}

/// <summary>
/// Phase 1: Represents a farm plot or field.
/// </summary>
public sealed class Plot
{
    public int PlotId { get; set; }
    public string PlotName { get; set; } = "";
    public string Location { get; set; } = "";
    public decimal AreaHectares { get; set; }
    public string SoilType { get; set; } = "";
    public string Notes { get; set; } = "";
    public DateTime CreatedAt { get; set; }

    public override string ToString() => $"{PlotName} ({AreaHectares:0.##} ha)";
}

/// <summary>
/// Phase 1: Represents a crop planting on a plot.
/// </summary>
public sealed class Crop
{
    public int CropId { get; set; }
    public int PlotId { get; set; }
    public string PlotName { get; set; } = "";
    public string CropName { get; set; } = "";
    public string Variety { get; set; } = "";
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
/// Phase 1: Represents a harvest entry recorded against a crop planting.
/// </summary>
public sealed class HarvestLog
{
    public int HarvestId { get; set; }
    public int CropId { get; set; }
    public string CropName { get; set; } = "";
    public string PlotName { get; set; } = "";
    public DateTime HarvestDate { get; set; } = DateTime.Today;
    public decimal QuantityKg { get; set; }
    public string QualityGrade { get; set; } = "Grade A";
    public string Notes { get; set; } = "";

    public override string ToString() =>
        $"#{HarvestId} {CropName} ({QuantityKg:N2} kg on {HarvestDate:yyyy-MM-dd})";
}

/// <summary>
/// Phase 2: Represents a farm expense entry.
/// </summary>
public sealed class Expense
{
    public int ExpenseId { get; set; }
    public int? PlotId { get; set; }
    public string PlotName { get; set; } = "";
    public int? CropId { get; set; }
    public string CropName { get; set; } = "";
    public DateTime ExpenseDate { get; set; } = DateTime.Today;
    public string Category { get; set; } = "Seeds";
    public string Description { get; set; } = "";
    public decimal Amount { get; set; }
}

/// <summary>
/// Phase 2: Represents a farm sale entry.
/// </summary>
public sealed class Sale
{
    public int SaleId { get; set; }
    public int? CropId { get; set; }
    public string CropName { get; set; } = "";
    public int? HarvestId { get; set; }
    public DateTime SaleDate { get; set; } = DateTime.Today;
    public string BuyerName { get; set; } = "";
    public decimal QuantityKg { get; set; }
    public decimal PricePerKg { get; set; }
    public decimal TotalAmount { get; set; }
    public string Notes { get; set; } = "";
}

/// <summary>
/// Phase 3: Represents a farm input or supply item in inventory.
/// </summary>
public sealed class InventoryItem
{
    public int ItemId { get; set; }
    public string ItemName { get; set; } = "";
    public string Category { get; set; } = "Fertilizer";
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = "kg";
    public decimal ReorderLevel { get; set; } = 10m;
    public DateTime LastUpdated { get; set; }
    public string Notes { get; set; } = "";

    public bool IsLowStock => Quantity <= ReorderLevel;
}

/// <summary>
/// Auto-computed summary row per crop planting for the Dashboard.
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
    public decimal TotalSalesAmount { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal NetProfit => TotalSalesAmount - TotalExpenses;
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
    public decimal TotalSales { get; set; }
    public decimal NetProfit => TotalSales - TotalExpenses;
    public int LowStockCount { get; set; }
    public IReadOnlyList<CropProductionSummaryRow> CropBreakdown { get; set; } = Array.Empty<CropProductionSummaryRow>();
}
