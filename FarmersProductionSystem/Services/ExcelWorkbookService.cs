using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Xml.Linq;
using FarmersProductionSystem.Models;

namespace FarmersProductionSystem.Services;

/// <summary>
/// Pure .NET OpenXML (.xlsx) workbook generator with 5 organized phase sheets,
/// live Excel formulas, and Banana Plantation styling (zero external dependencies).
/// </summary>
public static class ExcelWorkbookService
{
    private static readonly XNamespace NsMain = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
    private static readonly XNamespace NsRel = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
    private static readonly XNamespace NsPkgRel = "http://schemas.openxmlformats.org/package/2006/relationships";
    private static readonly XNamespace NsContentTypes = "http://schemas.openxmlformats.org/package/2006/content-types";

    public static void ExportWorkbook(
        string outputPath,
        IReadOnlyList<Plot> plots,
        IReadOnlyList<Crop> crops,
        IReadOnlyList<HarvestLog> harvests,
        IReadOnlyList<Expense> expenses,
        IReadOnlyList<StockMovement> stockMovements,
        IReadOnlyList<InventoryItem> inventory,
        IReadOnlyList<BomItem> bomItems)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(outputPath);

        string? dir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrWhiteSpace(dir))
        {
            Directory.CreateDirectory(dir);
        }

        var summary = SummaryCalculator.BuildDashboardSummary(
            plots, crops, harvests, expenses, stockMovements, inventory, bomItems);

        var sheets = new List<(string Name, XDocument Xml, double[] ColWidths)>
        {
            BuildSummarySheet(summary, plots, crops, harvests, expenses, stockMovements, inventory, bomItems),
            BuildPhase1Sheet(plots, crops),
            BuildPhase2Sheet(harvests),
            BuildPhase3Sheet(stockMovements, expenses),
            BuildPhase4Sheet(inventory, bomItems)
        };

        using var fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None);
        using var zip = new ZipArchive(fs, ZipArchiveMode.Create, leaveOpen: false);

        WriteXmlEntry(zip, "[Content_Types].xml", BuildContentTypes(sheets.Count));
        WriteXmlEntry(zip, "_rels/.rels", BuildRootRels());
        WriteXmlEntry(zip, "xl/workbook.xml", BuildWorkbookXml(sheets.Select(s => s.Name).ToList()));
        WriteXmlEntry(zip, "xl/_rels/workbook.xml.rels", BuildWorkbookRels(sheets.Count));
        WriteXmlEntry(zip, "xl/styles.xml", BuildStylesXml());

        for (int i = 0; i < sheets.Count; i++)
        {
            WriteXmlEntry(zip, $"xl/worksheets/sheet{i + 1}.xml", sheets[i].Xml);
        }
    }

    private static (string, XDocument, double[]) BuildSummarySheet(
        DashboardSummary summary,
        IReadOnlyList<Plot> plots,
        IReadOnlyList<Crop> crops,
        IReadOnlyList<HarvestLog> harvests,
        IReadOnlyList<Expense> expenses,
        IReadOnlyList<StockMovement> stockMovements,
        IReadOnlyList<InventoryItem> inventory,
        IReadOnlyList<BomItem> bomItems)
    {
        var rows = new List<XElement>();
        int r = 1;

        rows.Add(MakeTitleRow(r++, "FARMERSPRODUCTION_SYSTEM — BANANA PLANTATION AUTO SUMMARY", 6));
        rows.Add(MakeSectionRow(r++, $"Generated: {DateTime.Now:yyyy-MM-dd HH:mm} | Organized 5-Tab Local & Excel Database", 6));
        r++;

        rows.Add(MakeHeaderRow(r++, new[] { "KPI Metric", "Value", "Unit / Notes", "Phase Source" }));

        int plotEnd = 5 + plots.Count - 1;
        int cropStart = 5 + plots.Count + 4;
        int cropEnd = cropStart + crops.Count - 1;
        int harvEnd = 5 + harvests.Count - 1;
        int movStart = 5;
        int movEnd = movStart + stockMovements.Count - 1;
        int expStart = movStart + stockMovements.Count + 4;
        int expEnd = expStart + expenses.Count - 1;
        int invStart = 5;
        int invEnd = invStart + inventory.Count - 1;

        string fPlots = plots.Count > 0 ? $"COUNTA('Phase 1 - Plots & Bananas'!A5:A{plotEnd})" : "0";
        string fHa = plots.Count > 0 ? $"SUM('Phase 1 - Plots & Bananas'!D5:D{plotEnd})" : "0";
        string fCrops = crops.Count > 0 ? $"COUNTA('Phase 1 - Plots & Bananas'!A{cropStart}:A{cropEnd})" : "0";
        string fHarvKg = harvests.Count > 0 ? $"SUM('Phase 2 - Harvest Logs'!E5:E{harvEnd})" : "0";
        string fStockIn = stockMovements.Count > 0 ? $"SUMIF('Phase 3 - Stock & Expenses'!C{movStart}:C{movEnd},\"Stock In\",'Phase 3 - Stock & Expenses'!L{movStart}:L{movEnd})" : "0";
        string fStockOut = stockMovements.Count > 0 ? $"SUMIF('Phase 3 - Stock & Expenses'!C{movStart}:C{movEnd},\"Stock Out\",'Phase 3 - Stock & Expenses'!L{movStart}:L{movEnd})" : "0";
        string fExpenses = expenses.Count > 0 ? $"SUM('Phase 3 - Stock & Expenses'!G{expStart}:G{expEnd})" : "0";
        string fInvEstSales = inventory.Count > 0 ? $"SUM('Phase 4 - Inventory & BoM'!H{invStart}:H{invEnd})" : "0";
        string fLowStock = inventory.Count > 0 ? $"COUNTIF('Phase 4 - Inventory & BoM'!J{invStart}:J{invEnd},\"LOW STOCK\")" : "0";

        rows.Add(MakeKpiFormulaRow(r++, "Total Plantation Plots / Blocks", fPlots, summary.TotalPlots, 5, "plots", "Phase 1"));
        rows.Add(MakeKpiFormulaRow(r++, "Total Plantation Area", fHa, summary.TotalHectares, 5, "hectares", "Phase 1"));
        rows.Add(MakeKpiFormulaRow(r++, "Total Banana Crop Plantings", fCrops, summary.TotalCrops, 5, "plantings", "Phase 1"));
        rows.Add(MakeKpiFormulaRow(r++, "Total Banana Harvest Yield", fHarvKg, summary.TotalHarvestKg, 5, "kg", "Phase 2"));
        rows.Add(MakeKpiFormulaRow(r++, "Total Stock In Value (Packing Facilities)", fStockIn, summary.TotalStockInValue, 4, "PHP", "Phase 3"));
        rows.Add(MakeKpiFormulaRow(r++, "Total Stock Out Value (Sales / Dispatch)", fStockOut, summary.TotalStockOutValue, 4, "PHP", "Phase 3"));
        rows.Add(MakeKpiFormulaRow(r++, "Total Plantation & Packing Expenses", fExpenses, summary.TotalExpenses, 4, "PHP", "Phase 3"));
        rows.Add(MakeKpiFormulaRow(r++, "Net Plantation Profit (Stock Out - Expenses)", "B10-B11", summary.NetProfit, 6, "PHP", "Phase 3"));
        rows.Add(MakeKpiFormulaRow(r++, "Total Estimated Sales of Inventory", fInvEstSales, summary.TotalInventoryEstimatedSales, 6, "PHP", "Phase 4"));
        rows.Add(MakeKpiFormulaRow(r++, "Low-Stock Inventory Alerts", fLowStock, summary.LowStockCount, 5, "items", "Phase 4"));
        rows.Add(MakeKpiNumericRow(r++, "Bill of Materials (BoM) Component Lines", bomItems.Count, 5, "lines", "Phase 4"));

        r++;
        rows.Add(MakeSectionRow(r++, "PACKING FACILITY / AREA SUMMARY", 6));
        rows.Add(MakeHeaderRow(r++, new[] { "Packing Facility / Area", "Stock In Count", "Stock In Value (PHP)", "Stock Out Count", "Stock Out Value (PHP)", "Inventory Est. Sales (PHP)" }));
        foreach (var fac in summary.FacilityBreakdown)
        {
            rows.Add(MakeRow(r++,
                (fac.PackingFacility, 0, false),
                (fac.StockInCount, 5, true),
                (fac.StockInValue, 4, true),
                (fac.StockOutCount, 5, true),
                (fac.StockOutValue, 4, true),
                (fac.InventoryEstimatedSales, 4, true)));
        }

        r++;
        rows.Add(MakeSectionRow(r++, "BANANA PLANTING PRODUCTION BREAKDOWN", 7));
        rows.Add(MakeHeaderRow(r++, new[] { "Plot", "Banana Variety", "Status", "Harvests", "Total Yield (kg)", "Stock Out Value (PHP)", "Expenses (PHP)", "Net Profit (PHP)" }));
        foreach (var b in summary.CropBreakdown)
        {
            rows.Add(MakeRow(r++,
                (b.PlotName, 0, false),
                ($"{b.CropName} ({b.Variety})", 0, false),
                (b.Status, 0, false),
                (b.HarvestCount, 5, true),
                (b.TotalHarvestKg, 5, true),
                (b.TotalStockOutValue, 4, true),
                (b.TotalExpenses, 4, true),
                (b.NetProfit, 6, true)));
        }

        double[] widths = [38, 22, 22, 18, 22, 24, 20, 20];
        return ("Auto Summary", BuildSheetXml(rows, widths), widths);
    }

    private static (string, XDocument, double[]) BuildPhase1Sheet(IReadOnlyList<Plot> plots, IReadOnlyList<Crop> crops)
    {
        var rows = new List<XElement>();
        int r = 1;

        rows.Add(MakeTitleRow(r++, "PHASE 1: BANANA PLANTATION PLOTS & CROP PLANTINGS", 8));
        r++;
        rows.Add(MakeSectionRow(r++, "PHASE 1A: PLANTATION BLOCKS / PLOTS", 6));
        rows.Add(MakeHeaderRow(r++, new[] { "Plot ID", "Plot Name", "Location / Sector", "Area (ha)", "Soil Type", "Notes" }));

        int plotStart = r;
        foreach (var p in plots)
        {
            rows.Add(MakeRow(r++,
                (p.PlotId, 5, true),
                (p.PlotName, 0, false),
                (p.Location, 0, false),
                (p.AreaHectares, 5, true),
                (p.SoilType, 0, false),
                (p.Notes, 0, false)));
        }
        int plotEnd = Math.Max(plotStart, r - 1);
        rows.Add(MakeTotalFormulaRow(r++, "Total Plantation Area (ha)", $"SUM(D{plotStart}:D{plotEnd})", plots.Sum(p => p.AreaHectares), 3, 5, 6));

        r++;
        rows.Add(MakeSectionRow(r++, "PHASE 1B: BANANA CROP PLANTINGS", 8));
        rows.Add(MakeHeaderRow(r++, new[] { "Crop ID", "Plot", "Crop", "Banana Variety", "Planted Date", "Expected Harvest", "Status", "Notes" }));
        foreach (var c in crops)
        {
            rows.Add(MakeRow(r++,
                (c.CropId, 5, true),
                (c.PlotName, 0, false),
                (c.CropName, 0, false),
                (c.Variety, 0, false),
                (c.PlantedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), 0, false),
                (c.ExpectedHarvestDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "-", 0, false),
                (c.Status, 0, false),
                (c.Notes, 0, false)));
        }

        double[] widths = [12, 26, 24, 24, 16, 18, 14, 38];
        return ("Phase 1 - Plots & Bananas", BuildSheetXml(rows, widths), widths);
    }

    private static (string, XDocument, double[]) BuildPhase2Sheet(IReadOnlyList<HarvestLog> harvests)
    {
        var rows = new List<XElement>();
        int r = 1;

        rows.Add(MakeTitleRow(r++, "PHASE 2: BANANA HARVEST PRODUCTION LOGS", 7));
        r++;
        rows.Add(MakeSectionRow(r++, "HARVEST LOG ENTRIES", 7));
        rows.Add(MakeHeaderRow(r++, new[] { "Harvest ID", "Harvest Date", "Plot", "Banana Planting", "Quantity (kg)", "Quality Grade", "Notes" }));

        int start = r;
        foreach (var h in harvests)
        {
            rows.Add(MakeRow(r++,
                (h.HarvestId, 5, true),
                (h.HarvestDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), 0, false),
                (h.PlotName, 0, false),
                (h.CropName, 0, false),
                (h.QuantityKg, 5, true),
                (h.QualityGrade, 0, false),
                (h.Notes, 0, false)));
        }
        int end = Math.Max(start, r - 1);
        rows.Add(MakeTotalFormulaRow(r++, "Total Harvest Yield (kg)", harvests.Count > 0 ? $"SUM(E{start}:E{end})" : "0", harvests.Sum(h => h.QuantityKg), 4, 5, 7));

        double[] widths = [12, 16, 24, 26, 18, 22, 42];
        return ("Phase 2 - Harvest Logs", BuildSheetXml(rows, widths), widths);
    }

    private static (string, XDocument, double[]) BuildPhase3Sheet(IReadOnlyList<StockMovement> movements, IReadOnlyList<Expense> expenses)
    {
        var rows = new List<XElement>();
        int r = 1;

        rows.Add(MakeTitleRow(r++, "PHASE 3: PACKING FACILITY STOCK IN / STOCK OUT & EXPENSES", 13));
        r++;
        rows.Add(MakeSectionRow(r++, "PHASE 3B: PACKING FACILITY STOCK IN & STOCK OUT", 13));
        rows.Add(MakeHeaderRow(r++, new[]
        {
            "ID", "Date", "Movement Type", "Packing Facility / Area", "Item Category",
            "Item Name", "Crop", "Source / Buyer", "Qty", "Unit", "Unit Price (PHP)", "Total Value (PHP)", "Notes"
        }));

        int movStart = r;
        foreach (var m in movements)
        {
            decimal total = SummaryCalculator.ComputeMovementTotal(m);
            int rowIdx = r++;
            rows.Add(new XElement(NsMain + "row", new XAttribute("r", rowIdx),
                MakeCell($"A{rowIdx}", m.MovementId, 5, true),
                MakeCell($"B{rowIdx}", m.MovementDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), 0, false),
                MakeCell($"C{rowIdx}", m.MovementType, 0, false),
                MakeCell($"D{rowIdx}", m.PackingFacility, 0, false),
                MakeCell($"E{rowIdx}", m.ItemCategory, 0, false),
                MakeCell($"F{rowIdx}", m.ItemName, 0, false),
                MakeCell($"G{rowIdx}", string.IsNullOrEmpty(m.CropName) ? "-" : m.CropName, 0, false),
                MakeCell($"H{rowIdx}", m.PartyName, 0, false),
                MakeCell($"I{rowIdx}", m.Quantity, 5, true),
                MakeCell($"J{rowIdx}", m.Unit, 0, false),
                MakeCell($"K{rowIdx}", m.UnitPrice, 4, true),
                MakeFormulaCell($"L{rowIdx}", $"ROUND(I{rowIdx}*K{rowIdx},2)", total, 4),
                MakeCell($"M{rowIdx}", m.Notes, 0, false)
            ));
        }
        int movEnd = Math.Max(movStart, r - 1);
        decimal stockOutTotal = movements.Where(SummaryCalculator.IsStockOut).Sum(SummaryCalculator.ComputeMovementTotal);
        rows.Add(MakeTotalFormulaRow(
            r++,
            "Total Stock Out Value (Sales / Dispatches)",
            movements.Count > 0 ? $"SUMIF(C{movStart}:C{movEnd},\"Stock Out\",L{movStart}:L{movEnd})" : "0",
            stockOutTotal,
            11,
            6,
            13));

        r++;
        rows.Add(MakeSectionRow(r++, "PHASE 3A: PLANTATION & PACKING EXPENSES", 7));
        rows.Add(MakeHeaderRow(r++, new[] { "Expense ID", "Date", "Category", "Plot", "Crop", "Description", "Amount (PHP)" }));
        int expStart = r;
        foreach (var e in expenses)
        {
            rows.Add(MakeRow(r++,
                (e.ExpenseId, 5, true),
                (e.ExpenseDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), 0, false),
                (e.Category, 0, false),
                (string.IsNullOrEmpty(e.PlotName) ? "-" : e.PlotName, 0, false),
                (string.IsNullOrEmpty(e.CropName) ? "-" : e.CropName, 0, false),
                (e.Description, 0, false),
                (e.Amount, 4, true)));
        }
        int expEnd = Math.Max(expStart, r - 1);
        rows.Add(MakeTotalFormulaRow(
            r++,
            "Total Plantation Expenses (PHP)",
            expenses.Count > 0 ? $"SUM(G{expStart}:G{expEnd})" : "0",
            expenses.Sum(e => e.Amount),
            6,
            6,
            7));

        double[] widths = [10, 14, 14, 26, 22, 28, 24, 28, 12, 10, 16, 18, 36];
        return ("Phase 3 - Stock & Expenses", BuildSheetXml(rows, widths), widths);
    }

    private static (string, XDocument, double[]) BuildPhase4Sheet(IReadOnlyList<InventoryItem> inventory, IReadOnlyList<BomItem> bomItems)
    {
        var rows = new List<XElement>();
        int r = 1;

        rows.Add(MakeTitleRow(r++, "PHASE 4: FARM INVENTORY (EST. SALES) & BILL OF MATERIALS (BoM)", 11));
        r++;
        rows.Add(MakeSectionRow(r++, "PHASE 4A: PLANTATION & PACKING FACILITY INVENTORY", 11));
        rows.Add(MakeHeaderRow(r++, new[]
        {
            "Item ID", "Item Name", "Category", "Packing Facility / Area", "Quantity",
            "Unit", "Est. Unit Price (PHP)", "Estimated Sales (PHP)", "Reorder Level", "Stock State", "Notes"
        }));

        int invStart = r;
        foreach (var i in inventory)
        {
            int rowIdx = r++;
            int stateStyle = i.IsLowStock ? 8 : 0;
            rows.Add(new XElement(NsMain + "row", new XAttribute("r", rowIdx),
                MakeCell($"A{rowIdx}", i.ItemId, 5, true),
                MakeCell($"B{rowIdx}", i.ItemName, 0, false),
                MakeCell($"C{rowIdx}", i.Category, 0, false),
                MakeCell($"D{rowIdx}", i.PackingFacility, 0, false),
                MakeCell($"E{rowIdx}", i.Quantity, 5, true),
                MakeCell($"F{rowIdx}", i.Unit, 0, false),
                MakeCell($"G{rowIdx}", i.UnitPrice, 4, true),
                MakeFormulaCell($"H{rowIdx}", $"ROUND(E{rowIdx}*G{rowIdx},2)", i.EstimatedSalesValue, 4),
                MakeCell($"I{rowIdx}", i.ReorderLevel, 5, true),
                MakeFormulaCell($"J{rowIdx}", $"IF(E{rowIdx}<=I{rowIdx},\"LOW STOCK\",\"OK\")", i.IsLowStock ? "LOW STOCK" : "OK", stateStyle, isStringResult: true),
                MakeCell($"K{rowIdx}", i.Notes, 0, false)
            ));
        }
        int invEnd = Math.Max(invStart, r - 1);
        rows.Add(MakeTotalFormulaRow(
            r++,
            "TOTAL ESTIMATED SALES FOR FARM INVENTORY (PHP)",
            inventory.Count > 0 ? $"SUM(H{invStart}:H{invEnd})" : "0",
            inventory.Sum(i => i.EstimatedSalesValue),
            7,
            6,
            11));

        r++;
        rows.Add(MakeSectionRow(r++, "PHASE 4B: BILL OF MATERIALS (BoM) — PACKAGING BOXES, EPE FOAM, PE LINER BAG & BANANA", 10));
        rows.Add(MakeHeaderRow(r++, new[]
        {
            "BoM ID", "Pack Product", "Component Name", "Linked Inventory Item", "Packing Facility",
            "Qty / Box", "Unit", "Unit Cost (PHP)", "Line Cost / Box (PHP)", "Notes"
        }));

        int bomStart = r;
        foreach (var b in bomItems)
        {
            int rowIdx = r++;
            rows.Add(new XElement(NsMain + "row", new XAttribute("r", rowIdx),
                MakeCell($"A{rowIdx}", b.BomId, 5, true),
                MakeCell($"B{rowIdx}", b.PackProductName, 0, false),
                MakeCell($"C{rowIdx}", b.ComponentName, 0, false),
                MakeCell($"D{rowIdx}", string.IsNullOrEmpty(b.InventoryItemName) ? "-" : b.InventoryItemName, 0, false),
                MakeCell($"E{rowIdx}", b.PackingFacility, 0, false),
                MakeCell($"F{rowIdx}", b.QtyPerBox, 5, true),
                MakeCell($"G{rowIdx}", b.Unit, 0, false),
                MakeCell($"H{rowIdx}", b.UnitCost, 4, true),
                MakeFormulaCell($"I{rowIdx}", $"ROUND(F{rowIdx}*H{rowIdx},2)", b.LineCostPerBox, 4),
                MakeCell($"J{rowIdx}", b.Notes, 0, false)
            ));
        }
        int bomEnd = Math.Max(bomStart, r - 1);
        rows.Add(MakeTotalFormulaRow(
            r++,
            "Total BoM Cost Across Listed Lines (PHP)",
            bomItems.Count > 0 ? $"SUM(I{bomStart}:I{bomEnd})" : "0",
            bomItems.Sum(b => b.LineCostPerBox),
            8,
            6,
            10));

        double[] widths = [10, 30, 26, 26, 14, 12, 18, 22, 16, 14, 34];
        return ("Phase 4 - Inventory & BoM", BuildSheetXml(rows, widths), widths);
    }

    private static XDocument BuildSheetXml(List<XElement> rows, double[] colWidths)
    {
        var cols = new XElement(NsMain + "cols");
        for (int i = 0; i < colWidths.Length; i++)
        {
            cols.Add(new XElement(NsMain + "col",
                new XAttribute("min", i + 1),
                new XAttribute("max", i + 1),
                new XAttribute("width", colWidths[i].ToString(CultureInfo.InvariantCulture)),
                new XAttribute("customWidth", "1")));
        }

        return new XDocument(
            new XDeclaration("1.0", "utf-8", "yes"),
            new XElement(NsMain + "worksheet",
                new XAttribute("xmlns", NsMain.NamespaceName),
                new XElement(NsMain + "sheetViews",
                    new XElement(NsMain + "sheetView", new XAttribute("workbookViewId", "0"),
                        new XElement(NsMain + "pane", new XAttribute("ySplit", "0")))),
                cols,
                new XElement(NsMain + "sheetData", rows)));
    }

    private static XElement MakeTitleRow(int rowIdx, string title, int span)
    {
        var row = new XElement(NsMain + "row", new XAttribute("r", rowIdx), new XAttribute("ht", "24"), new XAttribute("customHeight", "1"));
        row.Add(MakeCell($"A{rowIdx}", title, 1, false));
        for (int c = 1; c < span; c++)
        {
            row.Add(MakeCell($"{ColName(c)}{rowIdx}", "", 1, false));
        }
        return row;
    }

    private static XElement MakeSectionRow(int rowIdx, string text, int span)
    {
        var row = new XElement(NsMain + "row", new XAttribute("r", rowIdx));
        row.Add(MakeCell($"A{rowIdx}", text, 2, false));
        for (int c = 1; c < span; c++)
        {
            row.Add(MakeCell($"{ColName(c)}{rowIdx}", "", 2, false));
        }
        return row;
    }

    private static XElement MakeHeaderRow(int rowIdx, IReadOnlyList<string> headers)
    {
        var row = new XElement(NsMain + "row", new XAttribute("r", rowIdx));
        for (int c = 0; c < headers.Count; c++)
        {
            row.Add(MakeCell($"{ColName(c)}{rowIdx}", headers[c], 3, false));
        }
        return row;
    }

    private static XElement MakeKpiFormulaRow(int rowIdx, string label, string formula, decimal cachedValue, int valStyle, string unit, string phase) =>
        new(NsMain + "row", new XAttribute("r", rowIdx),
            MakeCell($"A{rowIdx}", label, valStyle == 6 ? 7 : 0, false),
            MakeFormulaCell($"B{rowIdx}", formula, cachedValue, valStyle),
            MakeCell($"C{rowIdx}", unit, 0, false),
            MakeCell($"D{rowIdx}", phase, 0, false));

    private static XElement MakeKpiNumericRow(int rowIdx, string label, decimal val, int valStyle, string unit, string phase) =>
        new(NsMain + "row", new XAttribute("r", rowIdx),
            MakeCell($"A{rowIdx}", label, 0, false),
            MakeCell($"B{rowIdx}", val, valStyle, true),
            MakeCell($"C{rowIdx}", unit, 0, false),
            MakeCell($"D{rowIdx}", phase, 0, false));

    private static XElement MakeTotalFormulaRow(int rowIdx, string label, string formula, decimal cachedVal, int formulaColIdx, int valStyle, int totalCols)
    {
        var row = new XElement(NsMain + "row", new XAttribute("r", rowIdx));
        row.Add(MakeCell($"A{rowIdx}", label, 7, false));
        for (int c = 1; c < totalCols; c++)
        {
            if (c == formulaColIdx)
            {
                row.Add(MakeFormulaCell($"{ColName(c)}{rowIdx}", formula, cachedVal, valStyle));
            }
            else
            {
                row.Add(MakeCell($"{ColName(c)}{rowIdx}", "", 7, false));
            }
        }
        return row;
    }

    private static XElement MakeRow(int rowIdx, params (object Value, int Style, bool IsNumeric)[] cells)
    {
        var row = new XElement(NsMain + "row", new XAttribute("r", rowIdx));
        for (int c = 0; c < cells.Length; c++)
        {
            row.Add(MakeCell($"{ColName(c)}{rowIdx}", cells[c].Value, cells[c].Style, cells[c].IsNumeric));
        }
        return row;
    }

    private static XElement MakeCell(string reference, object value, int style, bool isNumeric)
    {
        if (isNumeric)
        {
            string numStr = Convert.ToDecimal(value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
            return new XElement(NsMain + "c",
                new XAttribute("r", reference),
                new XAttribute("s", style),
                new XAttribute("t", "n"),
                new XElement(NsMain + "v", numStr));
        }

        string text = value?.ToString() ?? "";
        return new XElement(NsMain + "c",
            new XAttribute("r", reference),
            new XAttribute("s", style),
            new XAttribute("t", "inlineStr"),
            new XElement(NsMain + "is",
                new XElement(NsMain + "t", text)));
    }

    private static XElement MakeFormulaCell(string reference, string formula, object cachedVal, int style, bool isStringResult = false)
    {
        var el = new XElement(NsMain + "c",
            new XAttribute("r", reference),
            new XAttribute("s", style));
        if (isStringResult)
        {
            el.Add(new XAttribute("t", "str"));
            el.Add(new XElement(NsMain + "f", formula));
            el.Add(new XElement(NsMain + "v", cachedVal?.ToString() ?? ""));
        }
        else
        {
            string numStr = Convert.ToDecimal(cachedVal, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
            el.Add(new XElement(NsMain + "f", formula));
            el.Add(new XElement(NsMain + "v", numStr));
        }
        return el;
    }

    private static string ColName(int index)
    {
        var sb = new StringBuilder();
        int n = index;
        while (n >= 0)
        {
            sb.Insert(0, (char)('A' + (n % 26)));
            n = (n / 26) - 1;
        }
        return sb.ToString();
    }

    private static void WriteXmlEntry(ZipArchive zip, string entryPath, XDocument doc)
    {
        var entry = zip.CreateEntry(entryPath, CompressionLevel.Optimal);
        using var stream = entry.Open();
        using var writer = new StreamWriter(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        doc.Save(writer);
    }

    private static XDocument BuildContentTypes(int sheetCount)
    {
        var root = new XElement(NsContentTypes + "Types",
            new XElement(NsContentTypes + "Default", new XAttribute("Extension", "rels"), new XAttribute("ContentType", "application/vnd.openxmlformats-package.relationships+xml")),
            new XElement(NsContentTypes + "Default", new XAttribute("Extension", "xml"), new XAttribute("ContentType", "application/xml")),
            new XElement(NsContentTypes + "Override", new XAttribute("PartName", "/xl/workbook.xml"), new XAttribute("ContentType", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml")),
            new XElement(NsContentTypes + "Override", new XAttribute("PartName", "/xl/styles.xml"), new XAttribute("ContentType", "application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml")));

        for (int i = 1; i <= sheetCount; i++)
        {
            root.Add(new XElement(NsContentTypes + "Override",
                new XAttribute("PartName", $"/xl/worksheets/sheet{i}.xml"),
                new XAttribute("ContentType", "application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml")));
        }

        return new XDocument(new XDeclaration("1.0", "utf-8", "yes"), root);
    }

    private static XDocument BuildRootRels() =>
        new(new XDeclaration("1.0", "utf-8", "yes"),
            new XElement(NsPkgRel + "Relationships",
                new XElement(NsPkgRel + "Relationship",
                    new XAttribute("Id", "rId1"),
                    new XAttribute("Type", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument"),
                    new XAttribute("Target", "xl/workbook.xml"))));

    private static XDocument BuildWorkbookXml(IReadOnlyList<string> sheetNames)
    {
        var sheetsEl = new XElement(NsMain + "sheets");
        for (int i = 0; i < sheetNames.Count; i++)
        {
            sheetsEl.Add(new XElement(NsMain + "sheet",
                new XAttribute("name", sheetNames[i]),
                new XAttribute("sheetId", i + 1),
                new XAttribute(NsRel + "id", $"rId{i + 1}")));
        }

        return new XDocument(new XDeclaration("1.0", "utf-8", "yes"),
            new XElement(NsMain + "workbook",
                new XAttribute("xmlns", NsMain.NamespaceName),
                new XAttribute(XNamespace.Xmlns + "r", NsRel.NamespaceName),
                sheetsEl));
    }

    private static XDocument BuildWorkbookRels(int sheetCount)
    {
        var rels = new XElement(NsPkgRel + "Relationships");
        for (int i = 1; i <= sheetCount; i++)
        {
            rels.Add(new XElement(NsPkgRel + "Relationship",
                new XAttribute("Id", $"rId{i}"),
                new XAttribute("Type", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet"),
                new XAttribute("Target", $"worksheets/sheet{i}.xml")));
        }
        rels.Add(new XElement(NsPkgRel + "Relationship",
            new XAttribute("Id", $"rId{sheetCount + 1}"),
            new XAttribute("Type", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles"),
            new XAttribute("Target", "styles.xml")));

        return new XDocument(new XDeclaration("1.0", "utf-8", "yes"), rels);
    }

    private static XDocument BuildStylesXml() =>
        new(new XDeclaration("1.0", "utf-8", "yes"),
            new XElement(NsMain + "styleSheet",
                new XAttribute("xmlns", NsMain.NamespaceName),
                new XElement(NsMain + "numFmts", new XAttribute("count", "1"),
                    new XElement(NsMain + "numFmt", new XAttribute("numFmtId", "164"), new XAttribute("formatCode", "#,##0.00"))),
                new XElement(NsMain + "fonts", new XAttribute("count", "4"),
                    new XElement(NsMain + "font",
                        new XElement(NsMain + "sz", new XAttribute("val", "10")),
                        new XElement(NsMain + "name", new XAttribute("val", "Segoe UI"))),
                    new XElement(NsMain + "font",
                        new XElement(NsMain + "b"),
                        new XElement(NsMain + "sz", new XAttribute("val", "13")),
                        new XElement(NsMain + "color", new XAttribute("rgb", "FFFFFFFF")),
                        new XElement(NsMain + "name", new XAttribute("val", "Segoe UI"))),
                    new XElement(NsMain + "font",
                        new XElement(NsMain + "b"),
                        new XElement(NsMain + "sz", new XAttribute("val", "10")),
                        new XElement(NsMain + "color", new XAttribute("rgb", "FFFFFFFF")),
                        new XElement(NsMain + "name", new XAttribute("val", "Segoe UI"))),
                    new XElement(NsMain + "font",
                        new XElement(NsMain + "b"),
                        new XElement(NsMain + "sz", new XAttribute("val", "10")),
                        new XElement(NsMain + "color", new XAttribute("rgb", "FF1B4332")),
                        new XElement(NsMain + "name", new XAttribute("val", "Segoe UI")))),
                new XElement(NsMain + "fills", new XAttribute("count", "6"),
                    new XElement(NsMain + "fill", new XElement(NsMain + "patternFill", new XAttribute("patternType", "none"))),
                    new XElement(NsMain + "fill", new XElement(NsMain + "patternFill", new XAttribute("patternType", "gray125"))),
                    new XElement(NsMain + "fill", new XElement(NsMain + "patternFill", new XAttribute("patternType", "solid"), new XElement(NsMain + "fgColor", new XAttribute("rgb", "FF1B4332")))),
                    new XElement(NsMain + "fill", new XElement(NsMain + "patternFill", new XAttribute("patternType", "solid"), new XElement(NsMain + "fgColor", new XAttribute("rgb", "FF2D6A4F")))),
                    new XElement(NsMain + "fill", new XElement(NsMain + "patternFill", new XAttribute("patternType", "solid"), new XElement(NsMain + "fgColor", new XAttribute("rgb", "FFD8F3DC")))),
                    new XElement(NsMain + "fill", new XElement(NsMain + "patternFill", new XAttribute("patternType", "solid"), new XElement(NsMain + "fgColor", new XAttribute("rgb", "FFFEEBEB"))))),
                new XElement(NsMain + "borders", new XAttribute("count", "2"),
                    new XElement(NsMain + "border"),
                    new XElement(NsMain + "border",
                        new XElement(NsMain + "left", new XAttribute("style", "thin"), new XElement(NsMain + "color", new XAttribute("rgb", "FFD8E2DC"))),
                        new XElement(NsMain + "right", new XAttribute("style", "thin"), new XElement(NsMain + "color", new XAttribute("rgb", "FFD8E2DC"))),
                        new XElement(NsMain + "top", new XAttribute("style", "thin"), new XElement(NsMain + "color", new XAttribute("rgb", "FFD8E2DC"))),
                        new XElement(NsMain + "bottom", new XAttribute("style", "thin"), new XElement(NsMain + "color", new XAttribute("rgb", "FFD8E2DC"))))),
                new XElement(NsMain + "cellStyleXfs", new XAttribute("count", "1"),
                    new XElement(NsMain + "xf", new XAttribute("numFmtId", "0"), new XAttribute("fontId", "0"), new XAttribute("fillId", "0"), new XAttribute("borderId", "0"))),
                new XElement(NsMain + "cellXfs", new XAttribute("count", "9"),
                    // 0: default text
                    new XElement(NsMain + "xf", new XAttribute("numFmtId", "0"), new XAttribute("fontId", "0"), new XAttribute("fillId", "0"), new XAttribute("borderId", "1"), new XAttribute("xfId", "0")),
                    // 1: title banner
                    new XElement(NsMain + "xf", new XAttribute("numFmtId", "0"), new XAttribute("fontId", "1"), new XAttribute("fillId", "2"), new XAttribute("borderId", "0"), new XAttribute("xfId", "0"), new XAttribute("applyFont", "1"), new XAttribute("applyFill", "1")),
                    // 2: section header
                    new XElement(NsMain + "xf", new XAttribute("numFmtId", "0"), new XAttribute("fontId", "2"), new XAttribute("fillId", "3"), new XAttribute("borderId", "0"), new XAttribute("xfId", "0"), new XAttribute("applyFont", "1"), new XAttribute("applyFill", "1")),
                    // 3: table header
                    new XElement(NsMain + "xf", new XAttribute("numFmtId", "0"), new XAttribute("fontId", "2"), new XAttribute("fillId", "2"), new XAttribute("borderId", "1"), new XAttribute("xfId", "0"), new XAttribute("applyFont", "1"), new XAttribute("applyFill", "1")),
                    // 4: currency/decimal
                    new XElement(NsMain + "xf", new XAttribute("numFmtId", "164"), new XAttribute("fontId", "0"), new XAttribute("fillId", "0"), new XAttribute("borderId", "1"), new XAttribute("xfId", "0"), new XAttribute("applyNumberFormat", "1")),
                    // 5: numeric
                    new XElement(NsMain + "xf", new XAttribute("numFmtId", "164"), new XAttribute("fontId", "0"), new XAttribute("fillId", "0"), new XAttribute("borderId", "1"), new XAttribute("xfId", "0"), new XAttribute("applyNumberFormat", "1")),
                    // 6: bold currency total
                    new XElement(NsMain + "xf", new XAttribute("numFmtId", "164"), new XAttribute("fontId", "3"), new XAttribute("fillId", "4"), new XAttribute("borderId", "1"), new XAttribute("xfId", "0"), new XAttribute("applyNumberFormat", "1"), new XAttribute("applyFont", "1"), new XAttribute("applyFill", "1")),
                    // 7: bold label total
                    new XElement(NsMain + "xf", new XAttribute("numFmtId", "0"), new XAttribute("fontId", "3"), new XAttribute("fillId", "4"), new XAttribute("borderId", "1"), new XAttribute("xfId", "0"), new XAttribute("applyFont", "1"), new XAttribute("applyFill", "1")),
                    // 8: low stock warning
                    new XElement(NsMain + "xf", new XAttribute("numFmtId", "0"), new XAttribute("fontId", "3"), new XAttribute("fillId", "5"), new XAttribute("borderId", "1"), new XAttribute("xfId", "0"), new XAttribute("applyFont", "1"), new XAttribute("applyFill", "1")))));
}
