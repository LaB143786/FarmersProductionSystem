using System.IO.Compression;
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

// 1. SummaryCalculator & Inventory Estimated Sales + Stock In/Out + Packing Facility tests
var plots = new List<Plot>
{
    new() { PlotId = 1, PlotName = "Block A - Cavendish", AreaHectares = 3.5m },
    new() { PlotId = 2, PlotName = "Block B - Lakatan", AreaHectares = 2.2m }
};

var crops = new List<Crop>
{
    new() { CropId = 10, PlotId = 1, PlotName = "Block A - Cavendish", CropName = "Banana", Variety = "Cavendish", Status = "Harvested" },
    new() { CropId = 11, PlotId = 2, PlotName = "Block B - Lakatan", CropName = "Banana", Variety = "Lakatan", Status = "Growing" }
};

var harvests = new List<HarvestLog>
{
    new() { HarvestId = 1, CropId = 10, CropName = "Banana", QuantityKg = 4200m },
    new() { HarvestId = 2, CropId = 10, CropName = "Banana", QuantityKg = 3150m }
};

var expenses = new List<Expense>
{
    new() { ExpenseId = 1, CropId = 10, Category = "Fertilizer", Amount = 24800m },
    new() { ExpenseId = 2, CropId = null, Category = "Packaging Materials (BoM)", Amount = 15200m }
};

var movements = new List<StockMovement>
{
    new() { MovementId = 1, MovementType = "Stock In", PackingFacility = "Packing House 1 - Main", CropId = 10, Quantity = 200m, UnitPrice = 680m, TotalValue = 0m },
    new() { MovementId = 2, MovementType = "Stock Out", PackingFacility = "Packing House 1 - Main", CropId = 10, Quantity = 150m, UnitPrice = 680m, TotalValue = 0m },
    new() { MovementId = 3, MovementType = "Stock Out", PackingFacility = "Packing House 2 - North", CropId = 11, Quantity = 40m, UnitPrice = 750m, TotalValue = 30000m }
};

var inventory = new List<InventoryItem>
{
    new() { ItemId = 1, ItemName = "Packaging Boxes", PackingFacility = "Packing House 1 - Main", Quantity = 100m, UnitPrice = 48m, ReorderLevel = 50m },
    new() { ItemId = 2, ItemName = "PE Liner Bag", PackingFacility = "Packing House 1 - Main", Quantity = 10m, UnitPrice = 4.5m, ReorderLevel = 20m }
};

var bomItems = new List<BomItem>
{
    new() { BomId = 1, PackProductName = "Cavendish Box", ComponentName = "Packaging Boxes", QtyPerBox = 1m, UnitCost = 48m },
    new() { BomId = 2, PackProductName = "Cavendish Box", ComponentName = "EPE Foam", QtyPerBox = 2m, UnitCost = 6.5m },
    new() { BomId = 3, PackProductName = "Cavendish Box", ComponentName = "Polyethylene (PE) Liner Bag", QtyPerBox = 1m, UnitCost = 4.5m },
    new() { BomId = 4, PackProductName = "Cavendish Box", ComponentName = "Banana (Fresh Harvest)", QtyPerBox = 13.5m, UnitCost = 35m }
};

var summary = SummaryCalculator.BuildDashboardSummary(plots, crops, harvests, expenses, movements, inventory, bomItems);

AssertEqual(2, summary.TotalPlots, "Dashboard TotalPlots");
AssertEqual(5.7m, summary.TotalHectares, "Dashboard TotalHectares");
AssertEqual(7350m, summary.TotalHarvestKg, "Dashboard TotalHarvestKg");
AssertEqual(40000m, summary.TotalExpenses, "Dashboard TotalExpenses");
AssertEqual(136000m, summary.TotalStockInValue, "Dashboard TotalStockInValue");
AssertEqual(132000m, summary.TotalStockOutValue, "Dashboard TotalStockOutValue");
AssertEqual(92000m, summary.NetProfit, "Dashboard NetProfit");
AssertEqual(4845m, summary.TotalInventoryEstimatedSales, "Dashboard TotalInventoryEstimatedSales");
AssertEqual(1, summary.LowStockCount, "Dashboard LowStockCount");
AssertEqual(4, summary.TotalBomComponents, "Dashboard TotalBomComponents");
AssertEqual(2, summary.FacilityBreakdown.Count, "Dashboard FacilityBreakdown count");

var cavRow = summary.CropBreakdown.First(r => r.CropId == 10);
AssertEqual(102000m, cavRow.TotalStockOutValue, "Cavendish Stock Out value");
AssertEqual(77200m, cavRow.NetProfit, "Cavendish NetProfit");

// 2. LocalDatabaseStore + BoM packing consumption + Excel export round-trip
string tempDir = Path.Combine(Path.GetTempPath(), $"banana_test_{Guid.NewGuid():N}");
Directory.CreateDirectory(tempDir);
string tempDbPath = Path.Combine(tempDir, "banana_local.json");
string tempXlsxPath = Path.Combine(tempDir, "banana_test.xlsx");
string tempSettingsPath = Path.Combine(tempDir, "settings.json");

try
{
    var settings = new DbSettings
    {
        StorageMode = "Local",
        LocalDatabasePath = tempDbPath,
        Host = "127.0.0.1",
        Port = 3307,
        Database = "banana_test_db"
    };
    DbSettingsStore.Save(settings, tempSettingsPath);
    var loaded = DbSettingsStore.Load(tempSettingsPath);

    AssertTrue(loaded.IsLocalMode, "DbSettingsStore Local mode round-trip");
    AssertEqual(tempDbPath, loaded.LocalDatabasePath, "DbSettingsStore LocalDatabasePath round-trip");

    var repo = new FarmRepository(loaded);
    var seededBom = repo.GetBomItems();
    AssertEqual(8, seededBom.Count, "Seeded BoM includes 4 components x 2 pack products");

    repo.ConsumeBomAndPack("Cavendish Export Box (13.5 kg)", 10, "Packing House 1 - Main", 680m);
    var updatedInv = repo.GetInventoryItems();
    var boxInv = updatedInv.First(i => i.ItemId == 4);
    var epeInv = updatedInv.First(i => i.ItemId == 5);
    var peInv = updatedInv.First(i => i.ItemId == 6);
    var banInv = updatedInv.First(i => i.ItemId == 2);

    AssertEqual(440m, boxInv.Quantity, "BoM deducted 10 Packaging Boxes");
    AssertEqual(880m, epeInv.Quantity, "BoM deducted 20 EPE Foam sheets");
    AssertEqual(110m, peInv.Quantity, "BoM deducted 10 PE Liner Bags");
    AssertEqual(1485m, banInv.Quantity, "BoM deducted 135 kg Bananas");

    ExcelWorkbookService.ExportWorkbook(
        tempXlsxPath,
        repo.GetPlots(),
        repo.GetCrops(),
        repo.GetHarvestLogs(),
        repo.GetExpenses(),
        repo.GetStockMovements(),
        updatedInv,
        seededBom);

    AssertTrue(File.Exists(tempXlsxPath), "Excel workbook file generated");
    using var zip = ZipFile.OpenRead(tempXlsxPath);
    AssertTrue(zip.GetEntry("xl/workbook.xml") != null, "Excel archive has xl/workbook.xml");
    AssertTrue(zip.GetEntry("xl/worksheets/sheet5.xml") != null, "Excel archive has 5 worksheet tabs");
}
finally
{
    if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true);
}

// 3. MySQL Schema verification
AssertEqual(8, DatabaseInitializer.SchemaStatements.Count, "SchemaStatements includes 7 tables + 1 view");

Console.WriteLine($"\nSummary: {passed} passed, {failed} failed.");
return failed == 0 ? 0 : 1;
