using FarmersProductionSystem.Controls;
using FarmersProductionSystem.Data;
using FarmersProductionSystem.Models;
using FarmersProductionSystem.Services;

namespace FarmersProductionSystem.Forms;

public partial class MainForm : Form
{
    private DbSettings _settings;
    private readonly FarmRepository _repo;

    private readonly DashboardTab _dashboardTab;
    private readonly PlotsCropsTab _plotsCropsTab;
    private readonly HarvestsTab _harvestsTab;
    private readonly ExpensesSalesTab _expensesSalesTab;
    private readonly InventoryTab _inventoryTab;

    public MainForm()
    {
        InitializeComponent();

        _settings = DbSettingsStore.Load();
        _repo = new FarmRepository(_settings);

        _dashboardTab = new DashboardTab { Dock = DockStyle.Fill };
        _plotsCropsTab = new PlotsCropsTab(_repo, RefreshAllData) { Dock = DockStyle.Fill };
        _harvestsTab = new HarvestsTab(_repo, RefreshAllData) { Dock = DockStyle.Fill };
        _expensesSalesTab = new ExpensesSalesTab(_repo, RefreshAllData) { Dock = DockStyle.Fill };
        _inventoryTab = new InventoryTab(_repo, RefreshAllData) { Dock = DockStyle.Fill };

        tabDashboard.Controls.Add(_dashboardTab);
        tabPlotsCrops.Controls.Add(_plotsCropsTab);
        tabHarvests.Controls.Add(_harvestsTab);
        tabExpensesSales.Controls.Add(_expensesSalesTab);
        tabInventory.Controls.Add(_inventoryTab);

        Shown += (_, _) => RefreshAllData();
    }

    private void BtnDbSettings_Click(object? sender, EventArgs e)
    {
        using var dlg = new DbSettingsForm(_settings);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            _settings = dlg.Settings;
            _repo.UpdateSettings(_settings);
            RefreshAllData();
        }
    }

    private void BtnInitSchema_Click(object? sender, EventArgs e)
    {
        try
        {
            DatabaseInitializer.InitializeSchema(_settings);
            UiHelpers.ShowInfo(
                this,
                $"MySQL database '{_settings.Database}' and all Phase 1–3 tables were created/verified.");
            RefreshAllData();
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(
                this,
                "Could not initialize MySQL schema. Check DB Settings and ensure MySQL Server is running.",
                ex);
        }
    }

    private void RefreshAllData()
    {
        try
        {
            var plots = _repo.GetPlots();
            var crops = _repo.GetCrops();
            var harvests = _repo.GetHarvestLogs();
            var expenses = _repo.GetExpenses();
            var sales = _repo.GetSales();
            var inventory = _repo.GetInventoryItems();

            var summary = SummaryCalculator.BuildDashboardSummary(
                plots, crops, harvests, expenses, sales, inventory);

            _dashboardTab.BindSummary(summary, harvests);
            _plotsCropsTab.BindData(plots, crops);
            _harvestsTab.BindData(crops, harvests);
            _expensesSalesTab.BindData(plots, crops, harvests, expenses, sales);
            _inventoryTab.BindData(inventory);

            lblConnectionStatus.ForeColor = UiHelpers.HeaderGreen;
            lblConnectionStatus.Text =
                $"Connected to MySQL: {_settings.Host}:{_settings.Port} / {_settings.Database}";
            lblLastUpdated.Text = $"Last refreshed: {DateTime.Now:HH:mm:ss}";
        }
        catch (Exception ex)
        {
            lblConnectionStatus.ForeColor = UiHelpers.DangerRed;
            lblConnectionStatus.Text =
                $"MySQL not connected ({ex.Message}). Click 'DB Settings' or 'Init DB Schema' once MySQL is running.";
            lblLastUpdated.Text = "";
        }
    }
}
