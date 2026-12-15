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
    private readonly ExpensesStockTab _expensesStockTab;
    private readonly InventoryBomTab _inventoryBomTab;

    private int _userId;
    private string _userName = "";

    /// <summary>True when the user clicked Logout (Program.cs then shows the login screen again).</summary>
    public bool LogoutRequested { get; private set; }

    public MainForm()
    {
        InitializeComponent();

        _settings = DbSettingsStore.Load();
        _repo = new FarmRepository(_settings);

        _dashboardTab = new DashboardTab { Dock = DockStyle.Fill };
        _plotsCropsTab = new PlotsCropsTab(_repo, RefreshAllData) { Dock = DockStyle.Fill };
        _harvestsTab = new HarvestsTab(_repo, RefreshAllData) { Dock = DockStyle.Fill };
        _expensesStockTab = new ExpensesStockTab(_repo, RefreshAllData) { Dock = DockStyle.Fill };
        _inventoryBomTab = new InventoryBomTab(_repo, RefreshAllData) { Dock = DockStyle.Fill };

        tabDashboard.Controls.Add(_dashboardTab);
        tabPlotsCrops.Controls.Add(_plotsCropsTab);
        tabHarvests.Controls.Add(_harvestsTab);
        tabExpensesStock.Controls.Add(_expensesStockTab);
        tabInventoryBom.Controls.Add(_inventoryBomTab);

        Shown += (_, _) => RefreshAllData();
    }

    /// <summary>Used by Program.cs after a successful login.</summary>
    public MainForm(int userId, string userName) : this()
    {
        _userId = userId;
        _userName = userName;
        Text = $"{Text}  -  {userName}";
    }

    private void BtnLogout_Click(object? sender, EventArgs e)
    {
        LogoutRequested = true;
        Close();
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
            string msg = _settings.IsLocalMode
                ? $"Local Banana Plantation database verified/initialized at:\n{_repo.LocalFilePath}"
                : $"MySQL database '{_settings.Database}' and all Phase 1–4 tables were created/verified.";
            UiHelpers.ShowInfo(this, msg);
            RefreshAllData();
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(
                this,
                "Could not initialize database. Check DB Settings.",
                ex);
        }
    }

    private void BtnExportExcel_Click(object? sender, EventArgs e)
    {
        try
        {
            string defaultDir = Path.GetDirectoryName(_repo.LocalFilePath) ?? AppContext.BaseDirectory;
            using var sfd = new SaveFileDialog
            {
                Title = "Export Banana Plantation Database to Excel (.xlsx)",
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                InitialDirectory = Directory.Exists(defaultDir) ? defaultDir : AppContext.BaseDirectory,
                FileName = "FarmersProduction_System_Database.xlsx"
            };

            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            var plots = _repo.GetPlots();
            var crops = _repo.GetCrops();
            var harvests = _repo.GetHarvestLogs();
            var expenses = _repo.GetExpenses();
            var movements = _repo.GetStockMovements();
            var inventory = _repo.GetInventoryItems();
            var bomItems = _repo.GetBomItems();

            ExcelWorkbookService.ExportWorkbook(
                sfd.FileName, plots, crops, harvests, expenses, movements, inventory, bomItems);

            UiHelpers.ShowInfo(this, $"Excel workbook exported successfully (5 organized Phase tabs):\n{sfd.FileName}");
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(this, "Excel Export Error", ex);
        }
    }

    private void RefreshAllData()
    {
        string who = _userId > 0 ? $"User: {_userName} (ID: {_userId})  |  " : "";

        try
        {
            var plots = _repo.GetPlots();
            var crops = _repo.GetCrops();
            var harvests = _repo.GetHarvestLogs();
            var expenses = _repo.GetExpenses();
            var movements = _repo.GetStockMovements();
            var inventory = _repo.GetInventoryItems();
            var bomItems = _repo.GetBomItems();

            var summary = SummaryCalculator.BuildDashboardSummary(
                plots, crops, harvests, expenses, movements, inventory, bomItems);

            _dashboardTab.BindSummary(summary, harvests);
            _plotsCropsTab.BindData(plots, crops);
            _harvestsTab.BindData(crops, harvests);
            _expensesStockTab.BindData(plots, crops, harvests, expenses, movements);
            _inventoryBomTab.BindData(inventory, bomItems);

            lblConnectionStatus.ForeColor = UiHelpers.HeaderGreen;
            lblConnectionStatus.Text = who + (_settings.IsLocalMode
                ? $"Local DB Active: {_repo.LocalFilePath}"
                : $"Connected to MySQL: {_settings.Host}:{_settings.Port} / {_settings.Database}");
            lblLastUpdated.Text = $"Last refreshed: {DateTime.Now:HH:mm:ss}";
        }
        catch (Exception ex)
        {
            lblConnectionStatus.ForeColor = UiHelpers.DangerRed;
            lblConnectionStatus.Text = who +
                $"Database error ({ex.Message}). Click 'DB Settings' or 'Init DB'.";
            lblLastUpdated.Text = "";
        }
    }
}