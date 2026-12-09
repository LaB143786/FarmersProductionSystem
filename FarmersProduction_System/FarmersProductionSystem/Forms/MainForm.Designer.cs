namespace FarmersProductionSystem.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlHeader = null!;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private FlowLayoutPanel pnlHeaderButtons = null!;
    private Button btnDbSettings = null!;
    private Button btnInitSchema = null!;
    private Button btnExportExcel = null!;
    private Button btnRefresh = null!;
    private TabControl tabMain = null!;
    private TabPage tabDashboard = null!;
    private TabPage tabPlotsCrops = null!;
    private TabPage tabHarvests = null!;
    private TabPage tabExpensesStock = null!;
    private TabPage tabInventoryBom = null!;
    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel lblConnectionStatus = null!;
    private ToolStripStatusLabel lblLastUpdated = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        pnlHeaderButtons = new FlowLayoutPanel();
        btnDbSettings = new Button();
        btnInitSchema = new Button();
        btnExportExcel = new Button();
        btnRefresh = new Button();
        tabMain = new TabControl();
        tabDashboard = new TabPage();
        tabPlotsCrops = new TabPage();
        tabHarvests = new TabPage();
        tabExpensesStock = new TabPage();
        tabInventoryBom = new TabPage();
        statusStrip = new StatusStrip();
        lblConnectionStatus = new ToolStripStatusLabel();
        lblLastUpdated = new ToolStripStatusLabel();

        pnlHeader.SuspendLayout();
        pnlHeaderButtons.SuspendLayout();
        tabMain.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();

        // Header
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Height = 68;
        pnlHeader.BackColor = UiHelpers.HeaderGreen;
        pnlHeader.Padding = new Padding(16, 10, 16, 10);

        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(16, 10);
        lblTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Text = "FarmersProduction_System";

        lblSubtitle.AutoSize = true;
        lblSubtitle.Location = new Point(18, 39);
        lblSubtitle.Font = new Font("Segoe UI", 8.75F);
        lblSubtitle.ForeColor = Color.FromArgb(200, 230, 212);
        lblSubtitle.Text = "Banana Plantation  |  Phase 1: Plots & Bananas  |  Phase 2: Harvests  |  Phase 3: Stock In/Out & Expenses  |  Phase 4: Inventory & BoM";

        pnlHeaderButtons.Dock = DockStyle.Right;
        pnlHeaderButtons.AutoSize = true;
        pnlHeaderButtons.FlowDirection = FlowDirection.LeftToRight;
        pnlHeaderButtons.WrapContents = false;
        pnlHeaderButtons.Padding = new Padding(0, 8, 0, 0);

        btnDbSettings.Text = "DB Settings";
        btnDbSettings.Size = new Size(98, 34);
        btnDbSettings.BackColor = UiHelpers.SecondarySlate;
        btnDbSettings.ForeColor = Color.White;
        btnDbSettings.FlatStyle = FlatStyle.Flat;
        btnDbSettings.FlatAppearance.BorderSize = 0;
        btnDbSettings.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnDbSettings.Cursor = Cursors.Hand;
        btnDbSettings.Click += BtnDbSettings_Click;

        btnInitSchema.Text = "Init DB";
        btnInitSchema.Size = new Size(80, 34);
        btnInitSchema.BackColor = UiHelpers.AmberWarn;
        btnInitSchema.ForeColor = Color.White;
        btnInitSchema.FlatStyle = FlatStyle.Flat;
        btnInitSchema.FlatAppearance.BorderSize = 0;
        btnInitSchema.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnInitSchema.Cursor = Cursors.Hand;
        btnInitSchema.Click += BtnInitSchema_Click;

        btnExportExcel.Text = "Export Excel (.xlsx)";
        btnExportExcel.Size = new Size(140, 34);
        btnExportExcel.BackColor = Color.FromArgb(24, 90, 157);
        btnExportExcel.ForeColor = Color.White;
        btnExportExcel.FlatStyle = FlatStyle.Flat;
        btnExportExcel.FlatAppearance.BorderSize = 0;
        btnExportExcel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnExportExcel.Cursor = Cursors.Hand;
        btnExportExcel.Click += BtnExportExcel_Click;

        btnRefresh.Text = "Refresh All";
        btnRefresh.Size = new Size(98, 34);
        btnRefresh.BackColor = UiHelpers.PrimaryGreen;
        btnRefresh.ForeColor = Color.White;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnRefresh.Cursor = Cursors.Hand;
        btnRefresh.Click += (_, _) => RefreshAllData();

        pnlHeaderButtons.Controls.AddRange(new Control[] { btnDbSettings, btnInitSchema, btnExportExcel, btnRefresh });
        pnlHeader.Controls.Add(pnlHeaderButtons);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSubtitle);

        // Tabs (5 organized tabs)
        tabMain.Dock = DockStyle.Fill;
        tabMain.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        tabMain.Padding = new Point(12, 6);

        tabDashboard.Text = "Auto Summary";
        tabPlotsCrops.Text = "Phase 1: Plots & Bananas";
        tabHarvests.Text = "Phase 2: Harvest Logs";
        tabExpensesStock.Text = "Phase 3: Stock In/Out & Expenses";
        tabInventoryBom.Text = "Phase 4: Inventory & BoM";

        tabMain.TabPages.AddRange(new[]
        {
            tabDashboard, tabPlotsCrops, tabHarvests, tabExpensesStock, tabInventoryBom
        });

        // Status strip
        statusStrip.BackColor = Color.FromArgb(232, 238, 234);
        lblConnectionStatus.Spring = true;
        lblConnectionStatus.TextAlign = ContentAlignment.MiddleLeft;
        lblConnectionStatus.Text = "Loading Banana Plantation database...";
        lblLastUpdated.Text = "";
        statusStrip.Items.AddRange(new ToolStripItem[] { lblConnectionStatus, lblLastUpdated });

        ClientSize = new Size(1280, 800);
        MinimumSize = new Size(1060, 700);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "FarmersProduction_System (Banana Plantation | Local DB & Excel + MySQL)";
        BackColor = UiHelpers.CanvasLight;

        Controls.Add(tabMain);
        Controls.Add(pnlHeader);
        Controls.Add(statusStrip);

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlHeaderButtons.ResumeLayout(false);
        tabMain.ResumeLayout(false);
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
