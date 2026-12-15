namespace FarmersProductionSystem.Forms;

partial class DbSettingsForm
{
    private System.ComponentModel.IContainer components = null!;
    private Label lblHeader = null!;
    private Label lblMode = null!;
    private ComboBox cboStorageMode = null!;
    private Label lblLocalPath = null!;
    private TextBox txtLocalPath = null!;
    private Button btnBrowseLocal = null!;
    private Label lblHost = null!;
    private TextBox txtHost = null!;
    private Label lblPort = null!;
    private NumericUpDown numPort = null!;
    private Label lblDatabase = null!;
    private TextBox txtDatabase = null!;
    private Label lblUser = null!;
    private TextBox txtUser = null!;
    private Label lblPassword = null!;
    private TextBox txtPassword = null!;
    private Label lblStatus = null!;
    private Button btnTest = null!;
    private Button btnInitSchema = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;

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
        lblHeader = new Label();
        lblMode = new Label();
        cboStorageMode = new ComboBox();
        lblLocalPath = new Label();
        txtLocalPath = new TextBox();
        btnBrowseLocal = new Button();
        lblHost = new Label();
        txtHost = new TextBox();
        lblPort = new Label();
        numPort = new NumericUpDown();
        lblDatabase = new Label();
        txtDatabase = new TextBox();
        lblUser = new Label();
        txtUser = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        lblStatus = new Label();
        btnTest = new Button();
        btnInitSchema = new Button();
        btnSave = new Button();
        btnCancel = new Button();
        ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
        SuspendLayout();

        lblHeader.Dock = DockStyle.Top;
        lblHeader.Height = 46;
        lblHeader.BackColor = UiHelpers.HeaderGreen;
        lblHeader.ForeColor = Color.White;
        lblHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHeader.Text = "  Database Settings (Local File DB or MySQL)";
        lblHeader.TextAlign = ContentAlignment.MiddleLeft;

        lblMode.Location = new Point(24, 64);
        lblMode.Size = new Size(115, 22);
        lblMode.Text = "Storage Mode:";
        cboStorageMode.Location = new Point(145, 61);
        cboStorageMode.Size = new Size(295, 25);
        cboStorageMode.DropDownStyle = ComboBoxStyle.DropDownList;
        cboStorageMode.Items.AddRange(new object[] { "Local", "MySQL" });
        cboStorageMode.SelectedIndexChanged += CboStorageMode_SelectedIndexChanged;

        lblLocalPath.Location = new Point(24, 101);
        lblLocalPath.Size = new Size(115, 22);
        lblLocalPath.Text = "Local DB File:";
        txtLocalPath.Location = new Point(145, 98);
        txtLocalPath.Size = new Size(215, 25);
        btnBrowseLocal.Location = new Point(366, 97);
        btnBrowseLocal.Size = new Size(74, 27);
        btnBrowseLocal.Text = "Browse...";
        btnBrowseLocal.Click += BtnBrowseLocal_Click;

        lblHost.Location = new Point(24, 142);
        lblHost.Size = new Size(115, 22);
        lblHost.Text = "MySQL Host:";
        txtHost.Location = new Point(145, 139);
        txtHost.Size = new Size(295, 25);

        lblPort.Location = new Point(24, 179);
        lblPort.Size = new Size(115, 22);
        lblPort.Text = "MySQL Port:";
        numPort.Location = new Point(145, 176);
        numPort.Size = new Size(120, 25);
        numPort.Minimum = 1;
        numPort.Maximum = 65535;
        numPort.Value = 3306;

        lblDatabase.Location = new Point(24, 216);
        lblDatabase.Size = new Size(115, 22);
        lblDatabase.Text = "Database Name:";
        txtDatabase.Location = new Point(145, 213);
        txtDatabase.Size = new Size(295, 25);

        lblUser.Location = new Point(24, 253);
        lblUser.Size = new Size(115, 22);
        lblUser.Text = "Username:";
        txtUser.Location = new Point(145, 250);
        txtUser.Size = new Size(295, 25);

        lblPassword.Location = new Point(24, 290);
        lblPassword.Size = new Size(115, 22);
        lblPassword.Text = "Password:";
        txtPassword.Location = new Point(145, 287);
        txtPassword.Size = new Size(295, 25);
        txtPassword.UseSystemPasswordChar = true;

        lblStatus.Location = new Point(24, 325);
        lblStatus.Size = new Size(416, 44);
        lblStatus.ForeColor = UiHelpers.SecondarySlate;
        lblStatus.Text = "Local mode works offline using a local JSON database + Excel export. Switch to MySQL for MySQL Workbench.";

        btnTest.Location = new Point(24, 380);
        btnTest.Size = new Size(125, 32);
        btnTest.Text = "Test / Check";
        btnTest.BackColor = UiHelpers.SecondarySlate;
        btnTest.ForeColor = Color.White;
        btnTest.FlatStyle = FlatStyle.Flat;
        btnTest.FlatAppearance.BorderSize = 0;
        btnTest.Click += BtnTest_Click;

        btnInitSchema.Location = new Point(157, 380);
        btnInitSchema.Size = new Size(145, 32);
        btnInitSchema.Text = "Create / Init DB";
        btnInitSchema.BackColor = UiHelpers.AmberWarn;
        btnInitSchema.ForeColor = Color.White;
        btnInitSchema.FlatStyle = FlatStyle.Flat;
        btnInitSchema.FlatAppearance.BorderSize = 0;
        btnInitSchema.Click += BtnInitSchema_Click;

        btnSave.Location = new Point(246, 426);
        btnSave.Size = new Size(95, 32);
        btnSave.Text = "Save";
        btnSave.BackColor = UiHelpers.PrimaryGreen;
        btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Click += BtnSave_Click;

        btnCancel.Location = new Point(349, 426);
        btnCancel.Size = new Size(91, 32);
        btnCancel.Text = "Cancel";
        btnCancel.BackColor = Color.LightGray;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.DialogResult = DialogResult.Cancel;

        AcceptButton = btnSave;
        CancelButton = btnCancel;
        ClientSize = new Size(466, 476);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Database Settings";
        BackColor = UiHelpers.CanvasLight;
        Font = new Font("Segoe UI", 9.5F);

        Controls.AddRange(new Control[]
        {
            lblHeader, lblMode, cboStorageMode, lblLocalPath, txtLocalPath, btnBrowseLocal,
            lblHost, txtHost, lblPort, numPort, lblDatabase, txtDatabase,
            lblUser, txtUser, lblPassword, txtPassword, lblStatus,
            btnTest, btnInitSchema, btnSave, btnCancel
        });

        ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
