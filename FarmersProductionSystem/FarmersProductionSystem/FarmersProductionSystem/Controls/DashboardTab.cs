using FarmersProductionSystem.Forms;
using FarmersProductionSystem.Models;

namespace FarmersProductionSystem.Controls;

/// <summary>
/// Auto-computed production summary dashboard across Phases 1, 2, and 3.
/// </summary>
public sealed class DashboardTab : UserControl
{
    private readonly Label _lblPlots;
    private readonly Label _lblCrops;
    private readonly Label _lblHarvestKg;
    private readonly Label _lblSales;
    private readonly Label _lblExpenses;
    private readonly Label _lblProfit;
    private readonly Label _lblLowStock;
    private readonly DataGridView _gridBreakdown;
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
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));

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

        kpiPanel.Controls.Add(UiHelpers.CreateKpiCard("Plots & Area (ha)", out _lblPlots, UiHelpers.PrimaryGreen), 0, 0);
        kpiPanel.Controls.Add(UiHelpers.CreateKpiCard("Active / Total Crops", out _lblCrops, Color.FromArgb(43, 122, 120)), 1, 0);
        kpiPanel.Controls.Add(UiHelpers.CreateKpiCard("Total Harvest Yield", out _lblHarvestKg, Color.FromArgb(64, 145, 108)), 2, 0);
        kpiPanel.Controls.Add(UiHelpers.CreateKpiCard("Low-Stock Items", out _lblLowStock, UiHelpers.AmberWarn), 3, 0);

        kpiPanel.Controls.Add(UiHelpers.CreateKpiCard("Total Sales (Phase 2)", out _lblSales, Color.FromArgb(30, 111, 92)), 0, 1);
        kpiPanel.Controls.Add(UiHelpers.CreateKpiCard("Total Expenses (Phase 2)", out _lblExpenses, UiHelpers.DangerRed), 1, 1);
        kpiPanel.Controls.Add(UiHelpers.CreateKpiCard("Net Farm Profit", out _lblProfit, UiHelpers.HeaderGreen), 2, 1);

        var infoCard = new Panel
        {
            BackColor = Color.FromArgb(233, 242, 237),
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(6),
            Padding = new Padding(12, 10, 12, 10),
            MinimumSize = new Size(175, 84)
        };
        infoCard.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8.75F),
            ForeColor = UiHelpers.HeaderGreen,
            Text = "Auto Summary updates live from MySQL.\nUse MySQL Workbench or the tabs to manage datasets across Phases 1–3."
        });
        kpiPanel.Controls.Add(infoCard, 3, 1);

        _gridBreakdown = new DataGridView { Dock = DockStyle.Fill };
        UiHelpers.StyleGrid(_gridBreakdown);

        var breakdownBox = new GroupBox
        {
            Text = "Auto Summary by Crop Planting (Yield, Sales, Expenses & Net Profit)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = UiHelpers.HeaderGreen,
            Padding = new Padding(8)
        };
        breakdownBox.Controls.Add(_gridBreakdown);

        _gridRecentHarvests = new DataGridView { Dock = DockStyle.Fill };
        UiHelpers.StyleGrid(_gridRecentHarvests);

        var recentBox = new GroupBox
        {
            Text = "Recent Harvest Logs",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = UiHelpers.HeaderGreen,
            Padding = new Padding(8)
        };
        recentBox.Controls.Add(_gridRecentHarvests);

        root.Controls.Add(kpiPanel, 0, 0);
        root.Controls.Add(breakdownBox, 0, 1);
        root.Controls.Add(recentBox, 0, 2);

        Controls.Add(root);
    }

    public void BindSummary(DashboardSummary summary, IReadOnlyList<HarvestLog> harvests)
    {
        _lblPlots.Text = $"{summary.TotalPlots} ({summary.TotalHectares:N2} ha)";
        _lblCrops.Text = $"{summary.ActiveGrowingCrops} active / {summary.TotalCrops}";
        _lblHarvestKg.Text = $"{summary.TotalHarvestKg:N2} kg";
        _lblSales.Text = $"PHP {summary.TotalSales:N2}";
        _lblExpenses.Text = $"PHP {summary.TotalExpenses:N2}";
        _lblProfit.Text = $"PHP {summary.NetProfit:N2}";
        _lblProfit.ForeColor = summary.NetProfit >= 0m ? UiHelpers.HeaderGreen : UiHelpers.DangerRed;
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
            Sales = b.TotalSalesAmount.ToString("N2"),
            Expenses = b.TotalExpenses.ToString("N2"),
            NetProfit = b.NetProfit.ToString("N2")
        }).ToList();

        if (_gridBreakdown.Columns["CropId"] is { } idCol)
        {
            idCol.Width = 65;
        }

        _gridRecentHarvests.DataSource = harvests.Take(15).Select(h => new
        {
            h.HarvestId,
            Date = h.HarvestDate.ToString("yyyy-MM-dd"),
            Plot = h.PlotName,
            Crop = h.CropName,
            QuantityKg = h.QuantityKg.ToString("N2"),
            Grade = h.QualityGrade,
            h.Notes
        }).ToList();
    }
}
