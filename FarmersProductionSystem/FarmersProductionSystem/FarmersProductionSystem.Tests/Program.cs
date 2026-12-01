using FarmersProductionSystem.Data;
using FarmersProductionSystem.Models;
using FarmersProductionSystem.Services;

int passed = 0;
int failed = 0;

void AssertEqual<T>(T expected, T actual, string testName)
{
    if (EqualityComparer<T>.Default.Equals(expected, actual))
    {
        Console.WriteLine($"[PASS] {testName}");
        passed++;
    }
    else
    {
        Console.WriteLine($"[FAIL] {testName}: expected '{expected}', got '{actual}'");
        failed++;
    }
}

void AssertTrue(bool condition, string testName)
{
    if (condition)
    {
        Console.WriteLine($"[PASS] {testName}");
        passed++;
    }
    else
    {
        Console.WriteLine($"[FAIL] {testName}: expected true, got false");
        failed++;
    }
}

// 1. SummaryCalculator tests
var plots = new List<Plot>
{
    new() { PlotId = 1, PlotName = "North Field", AreaHectares = 2.5m },
    new() { PlotId = 2, PlotName = "South Field", AreaHectares = 1.75m }
};

var crops = new List<Crop>
{
    new() { CropId = 10, PlotId = 1, PlotName = "North Field", CropName = "Rice", Variety = "Rc222", Status = "Harvested" },
    new() { CropId = 11, PlotId = 2, PlotName = "South Field", CropName = "Corn", Variety = "Hybrid", Status = "Growing" }
};

var harvests = new List<HarvestLog>
{
    new() { HarvestId = 1, CropId = 10, CropName = "Rice", QuantityKg = 1200.50m },
    new() { HarvestId = 2, CropId = 10, CropName = "Rice", QuantityKg = 800.00m }
};

var expenses = new List<Expense>
{
    new() { ExpenseId = 1, CropId = 10, Category = "Seeds", Amount = 5000m },
    new() { ExpenseId = 2, CropId = null, Category = "Fuel", Amount = 1500m }
};

var sales = new List<Sale>
{
    new() { SaleId = 1, CropId = 10, QuantityKg = 1000m, PricePerKg = 25m, TotalAmount = 0m },
    new() { SaleId = 2, CropId = 11, QuantityKg = 100m, PricePerKg = 30m, TotalAmount = 3000m }
};

var inventory = new List<InventoryItem>
{
    new() { ItemId = 1, ItemName = "Urea", Quantity = 3m, ReorderLevel = 5m },
    new() { ItemId = 2, ItemName = "Seed", Quantity = 20m, ReorderLevel = 10m }
};

var summary = SummaryCalculator.BuildDashboardSummary(plots, crops, harvests, expenses, sales, inventory);

AssertEqual(2, summary.TotalPlots, "Dashboard TotalPlots");
AssertEqual(4.25m, summary.TotalHectares, "Dashboard TotalHectares");
AssertEqual(2, summary.TotalCrops, "Dashboard TotalCrops");
AssertEqual(1, summary.ActiveGrowingCrops, "Dashboard ActiveGrowingCrops");
AssertEqual(1, summary.HarvestedCrops, "Dashboard HarvestedCrops");
AssertEqual(2000.50m, summary.TotalHarvestKg, "Dashboard TotalHarvestKg");
AssertEqual(6500m, summary.TotalExpenses, "Dashboard TotalExpenses");
AssertEqual(28000m, summary.TotalSales, "Dashboard TotalSales");
AssertEqual(21500m, summary.NetProfit, "Dashboard NetProfit");
AssertEqual(1, summary.LowStockCount, "Dashboard LowStockCount");
AssertEqual(2, summary.CropBreakdown.Count, "Dashboard CropBreakdown count");

var riceRow = summary.CropBreakdown.First(r => r.CropId == 10);
AssertEqual(2000.50m, riceRow.TotalHarvestKg, "Rice breakdown yield");
AssertEqual(2, riceRow.HarvestCount, "Rice breakdown harvest count");
AssertEqual(25000m, riceRow.TotalSalesAmount, "Rice breakdown sales");
AssertEqual(5000m, riceRow.TotalExpenses, "Rice breakdown expenses");
AssertEqual(20000m, riceRow.NetProfit, "Rice breakdown net profit");

// 2. DbSettingsStore round-trip & connection string
string tempSettingsFile = Path.Combine(Path.GetTempPath(), $"fps_test_{Guid.NewGuid():N}.json");
try
{
    var original = new DbSettings
    {
        Host = "127.0.0.1",
        Port = 3307,
        Database = "farmers_test_db",
        Username = "farmer_admin",
        Password = "secret"
    };
    DbSettingsStore.Save(original, tempSettingsFile);
    var loaded = DbSettingsStore.Load(tempSettingsFile);

    AssertEqual("127.0.0.1", loaded.Host, "DbSettingsStore Host round-trip");
    AssertEqual(3307u, loaded.Port, "DbSettingsStore Port round-trip");
    AssertEqual("farmers_test_db", loaded.Database, "DbSettingsStore Database round-trip");
    AssertEqual("farmer_admin", loaded.Username, "DbSettingsStore Username round-trip");

    string connStr = DbSettingsStore.BuildConnectionString(loaded, includeDatabase: true);
    AssertTrue(connStr.Contains("farmers_test_db", StringComparison.OrdinalIgnoreCase), "Connection string includes database");
    AssertTrue(connStr.Contains("3307", StringComparison.OrdinalIgnoreCase), "Connection string includes port");
}
finally
{
    if (File.Exists(tempSettingsFile)) File.Delete(tempSettingsFile);
}

// 3. Schema verification
AssertEqual(7, DatabaseInitializer.SchemaStatements.Count, "SchemaStatements includes 6 tables + 1 view");

Console.WriteLine($"\nSummary: {passed} passed, {failed} failed.");
return failed == 0 ? 0 : 1;
