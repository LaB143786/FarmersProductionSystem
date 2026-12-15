using FarmersProductionSystem.Forms;
using FarmersProductionSystem.Models;

namespace FarmersProductionSystem.Controls;

/// <summary>
/// Auto-computed Banana Plantation summary dashboard across Phases 1–4.
/// </summary>
public sealed class DashboardTab : UserControl
{
    private readonly Label _lblPlots;
    private readonly Label _lblCrops;
    private readonly Label _lblHarvestKg;
    private readonly Label _lblLowStock;
    private readonly Label _lblStockOut;
    private readonly Label _lblExpenses;
    private readonly Label _lblProfit;
    private readonly Label _lblInventoryEstSales;
    private readonly DataGridView _gridBreakdown;
    private readonly DataGridView _gridFacilities;
    private readonly DataGridView _gridRecentHarvests;

    public DashboardTab()
    {
        BackColor = UiHelpers.CanvasLight;
        Padding = new Padding(12);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 1
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));

        var kpiPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 4,
            RowCount = 2,
            Margin = new Padding(0, 0, 0, 8)
        };
        for (int i = 0; i < 4; i++)
        {
            kpiPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        }

        kpiPanel.Controls.Add(UiHelpers.CreateKpiCard("Plantation Plots & Area", out _lblPlots, UiHelpers.PrimaryGreen), 0, 0);
        kpiPanel.Controls.Add(UiHelpers.CreateKpiCard("Active / Total Banana Crops", out _lblCrops, Color.FromArgb(43, 122, 120)), 1, 0);
        kpiPanel.Controls.Add(UiHelpers.CreateKpiCard("Total Banana Harvest Yield", out _lblHarvestKg, Color.FromArgb(64, 145, 108)), 2, 0);
        kpiPanel.Controls.Add(UiHelpers.CreateKpiCard("Low-Stock Alerts", out _lblLowStock, UiHelpers.AmberWarn), 3, 0);

        kpiPanel.Controls.Add(UiHelpers.CreateKpiCard("Stock Out (Sales / Dispatch)", out _lblStockOut, Color.FromArgb(30, 111, 92)), 0, 1);
        kpiPanel.Controls.Add(UiHelpers.CreateKpiCard("Total Expenses (Phase 3)", out _lblExpenses, UiHelpers.DangerRed), 1, 1);
        kpiPanel.Controls.Add(UiHelpers.CreateKpiCard("Net Plantation Profit", out _lblProfit, UiHelpers.HeaderGreen), 2, 1);
        kpiPanel.Controls.Add(UiHelpers.CreateKpiCard("Inventory Est. Sales (Phase 4)", out _lblInventoryEstSales, Color.FromArgb(24, 90, 157)), 3, 1);

        _gridBreakdown = new DataGridView { Dock = DockStyle.Fill };
        UiHelpers.StyleGrid(_gridBreakdown);

        var breakdownBox = new GroupBox
        {
            Text = "Auto Summary by Banana Planting (Yield, Stock Out Value, Expenses & Net Profit)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = UiHelpers.HeaderGreen,
            Padding = new Padding(8)
        };
        breakdownBox.Controls.Add(_gridBreakdown);

        var bottomSplit = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            SplitterDistance = 620
        };

        _gridFacilities = new DataGridView { Dock = DockStyle.Fill };
        UiHelpers.StyleGrid(_gridFacilities);
        var facilityBox = new GroupBox
        {
            Text = "Packing Facility / Area Summary (Stock In, Stock Out & Inventory Est. Sales)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = UiHelpers.HeaderGreen,
            Padding = new Padding(8)
        };
        facilityBox.Controls.Add(_gridFacilities);

        _gridRecentHarvests = new DataGridView { Dock = DockStyle.Fill };
        UiHelpers.StyleGrid(_gridRecentHarvests);
        var recentBox = new GroupBox
        {
            Text = "Recent Banana Harvest Logs (Phase 2)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = UiHelpers.HeaderGreen,
            Padding = new Padding(8)
        };
        recentBox.Controls.Add(_gridRecentHarvests);

        bottomSplit.Panel1.Controls.Add(facilityBox);
        bottomSplit.Panel2.Controls.Add(recentBox);

        root.Controls.Add(kpiPanel, 0, 0);
        root.Controls.Add(breakdownBox, 0, 1);
        root.Controls.Add(bottomSplit, 0, 2);

        Controls.Add(root);
    }

    public void BindSummary(DashboardSummary summary, IReadOnlyList<HarvestLog> harvests)
    {
        _lblPlots.Text = $"{summary.TotalPlots} ({summary.TotalHectares:N2} ha)";
        _lblCrops.Text = $"{summary.ActiveGrowingCrops} active / {summary.TotalCrops}";
        _lblHarvestKg.Text = $"{summary.TotalHarvestKg:N2} kg";
        _lblStockOut.Text = $"PHP {summary.TotalStockOutValue:N2}";
        _lblExpenses.Text = $"PHP {summary.TotalExpenses:N2}";
        _lblProfit.Text = $"PHP {summary.NetProfit:N2}";
        _lblProfit.ForeColor = summary.NetProfit >= 0m ? UiHelpers.HeaderGreen : UiHelpers.DangerRed;
        _lblInventoryEstSales.Text = $"PHP {summary.TotalInventoryEstimatedSales:N2}";
        _lblLowStock.Text = summary.LowStockCount.ToString();
        _lblLowStock.ForeColor = summary.LowStockCount > 0 ? UiHelpers.DangerRed : UiHelpers.HeaderGreen;

        _gridBreakdown.DataSource = summary.CropBreakdown.Select(b => new
        {
            b.CropId,
            Plot = b.PlotName,
            Crop = b.CropName,
            b.Variety,
            b.Status,
            Harvests = b.HarvestCount,
            TotalYieldKg = b.TotalHarvestKg.ToString("N2"),
            StockOutSales = b.TotalStockOutValue.ToString("N2"),
            Expenses = b.TotalExpenses.ToString("N2"),
            NetProfit = b.NetProfit.ToString("N2")
        }).ToList();

        if (_gridBreakdown.Columns["CropId"] is { } idCol)
        {
            idCol.Width = 65;
        }

        _gridFacilities.DataSource = summary.FacilityBreakdown.Select(f => new
        {
            Facility = f.PackingFacility,
            InTx = f.StockInCount,
            StockInPHP = f.StockInValue.ToString("N2"),
            OutTx = f.StockOutCount,
            StockOutPHP = f.StockOutValue.ToString("N2"),
            InvEstSalesPHP = f.InventoryEstimatedSales.ToString("N2")
        }).ToList();

        _gridRecentHarvests.DataSource = harvests.Take(15).Select(h => new
        {
            h.HarvestId,
            Date = h.HarvestDate.ToString("yyyy-MM-dd"),
            Plot = h.PlotName,
            Banana = h.CropName,
            QuantityKg = h.QuantityKg.ToString("N2"),
            Grade = h.QualityGrade,
            h.Notes
        }).ToList();
    }
}
