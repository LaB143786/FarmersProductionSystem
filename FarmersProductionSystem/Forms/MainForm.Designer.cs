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
    private Button btnLogout = null!;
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

    private static void StyleHeaderButton(Button b, string text, int width, Color back)
    {
        b.Text = text;
        b.Size = new Size(width, 34);
        b.Margin = new Padding(4, 0, 4, 0);
        b.BackColor = back;
        b.ForeColor = Color.White;
        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 0;
        b.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        b.Cursor = Cursors.Hand;
        b.UseVisualStyleBackColor = false;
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
        btnLogout = new Button();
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

        // ---------- Header (dark green, tall) ----------
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Height = 100;
        pnlHeader.BackColor = Color.FromArgb(27, 77, 62);
        pnlHeader.Padding = new Padding(16, 10, 16, 10);

        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(22, 14);
        lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.BackColor = Color.Transparent;
        lblTitle.Text = "FarmersProduction_System — Banana Farm";

        lblSubtitle.AutoSize = true;
        lblSubtitle.Location = new Point(24, 62);
        lblSubtitle.Font = new Font("Segoe UI", 10F);
        lblSubtitle.ForeColor = Color.White;
        lblSubtitle.BackColor = Color.Transparent;
        lblSubtitle.Text = "Banana Plantation Management System";

        // ---------- Header buttons (right side) ----------
        pnlHeaderButtons.Dock = DockStyle.Right;
        pnlHeaderButtons.AutoSize = true;
        pnlHeaderButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHeaderButtons.FlowDirection = FlowDirection.LeftToRight;
        pnlHeaderButtons.WrapContents = false;
        pnlHeaderButtons.BackColor = Color.Transparent;
        pnlHeaderButtons.Padding = new Padding(0, 22, 0, 0);

        StyleHeaderButton(btnDbSettings, "DB", 80, Color.FromArgb(62, 94, 86));
        btnDbSettings.Click += BtnDbSettings_Click;

        StyleHeaderButton(btnInitSchema, "Init DB", 72, Color.FromArgb(200, 130, 25));
        btnInitSchema.Click += BtnInitSchema_Click;

        StyleHeaderButton(btnExportExcel, "Export Excel", 104, Color.FromArgb(24, 90, 157));
        btnExportExcel.Click += BtnExportExcel_Click;

        StyleHeaderButton(btnRefresh, "Refresh All", 92, Color.FromArgb(22, 120, 70));
        btnRefresh.FlatAppearance.BorderSize = 2;
        btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(120, 210, 160);
        btnRefresh.Click += (_, _) => RefreshAllData();

        StyleHeaderButton(btnLogout, "Logout", 76, Color.FromArgb(200, 45, 45));
        btnLogout.Click += BtnLogout_Click;

        pnlHeaderButtons.Controls.AddRange(new Control[]
        {
            btnDbSettings, btnInitSchema, btnExportExcel, btnRefresh, btnLogout
        });

        pnlHeader.Controls.Add(pnlHeaderButtons);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSubtitle);

        // ---------- Tabs ----------
        tabMain.Dock = DockStyle.Fill;
        tabMain.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        tabMain.Padding = new Point(14, 6);

        tabDashboard.Text = "Dashboard";
        tabPlotsCrops.Text = "Plots & Crops";
        tabHarvests.Text = "Harvest Logs";
        tabExpensesStock.Text = "Stock & Expenses";
        tabInventoryBom.Text = "Inventory & BoM";

        foreach (var tp in new[] { tabDashboard, tabPlotsCrops, tabHarvests, tabExpensesStock, tabInventoryBom })
        {
            tp.BackColor = Color.FromArgb(244, 246, 245);
            tp.Padding = new Padding(0);
        }

        tabMain.TabPages.AddRange(new[]
        {
            tabDashboard, tabPlotsCrops, tabHarvests, tabExpensesStock, tabInventoryBom
        });

        // ---------- Status strip ----------
        statusStrip.BackColor = Color.FromArgb(232, 238, 234);
        lblConnectionStatus.Spring = true;
        lblConnectionStatus.TextAlign = ContentAlignment.MiddleLeft;
        lblConnectionStatus.Text = "Loading Banana Plantation database...";
        lblLastUpdated.Text = "";
        statusStrip.Items.AddRange(new ToolStripItem[] { lblConnectionStatus, lblLastUpdated });

        // ---------- Form ----------
        ClientSize = new Size(1280, 800);
        MinimumSize = new Size(1060, 700);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Farmers Production System";
        BackColor = Color.FromArgb(244, 246, 245);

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