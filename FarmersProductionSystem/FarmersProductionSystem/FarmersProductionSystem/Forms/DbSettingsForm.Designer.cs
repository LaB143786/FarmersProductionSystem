namespace FarmersProductionSystem.Forms;

partial class DbSettingsForm
{
    private System.ComponentModel.IContainer components = null!;
    private Label lblHeader = null!;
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
        lblHeader.Text = "  MySQL Workbench Connection Settings";
        lblHeader.TextAlign = ContentAlignment.MiddleLeft;

        lblHost.Location = new Point(24, 68);
        lblHost.Size = new Size(110, 22);
        lblHost.Text = "Server / Host:";
        txtHost.Location = new Point(140, 65);
        txtHost.Size = new Size(270, 25);

        lblPort.Location = new Point(24, 105);
        lblPort.Size = new Size(110, 22);
        lblPort.Text = "Port:";
        numPort.Location = new Point(140, 102);
        numPort.Size = new Size(120, 25);
        numPort.Minimum = 1;
        numPort.Maximum = 65535;
        numPort.Value = 3306;

        lblDatabase.Location = new Point(24, 142);
        lblDatabase.Size = new Size(110, 22);
        lblDatabase.Text = "Database Name:";
        txtDatabase.Location = new Point(140, 139);
        txtDatabase.Size = new Size(270, 25);

        lblUser.Location = new Point(24, 179);
        lblUser.Size = new Size(110, 22);
        lblUser.Text = "Username:";
        txtUser.Location = new Point(140, 176);
        txtUser.Size = new Size(270, 25);

        lblPassword.Location = new Point(24, 216);
        lblPassword.Size = new Size(110, 22);
        lblPassword.Text = "Password:";
        txtPassword.Location = new Point(140, 213);
        txtPassword.Size = new Size(270, 25);
        txtPassword.UseSystemPasswordChar = true;

        lblStatus.Location = new Point(24, 252);
        lblStatus.Size = new Size(386, 44);
        lblStatus.ForeColor = UiHelpers.SecondarySlate;
        lblStatus.Text = "Configure your MySQL server credentials (same server used by MySQL Workbench).";

        btnTest.Location = new Point(24, 308);
        btnTest.Size = new Size(125, 32);
        btnTest.Text = "Test Connection";
        btnTest.BackColor = UiHelpers.SecondarySlate;
        btnTest.ForeColor = Color.White;
        btnTest.FlatStyle = FlatStyle.Flat;
        btnTest.FlatAppearance.BorderSize = 0;
        btnTest.Click += BtnTest_Click;

        btnInitSchema.Location = new Point(157, 308);
        btnInitSchema.Size = new Size(135, 32);
        btnInitSchema.Text = "Create DB & Tables";
        btnInitSchema.BackColor = UiHelpers.AmberWarn;
        btnInitSchema.ForeColor = Color.White;
        btnInitSchema.FlatStyle = FlatStyle.Flat;
        btnInitSchema.FlatAppearance.BorderSize = 0;
        btnInitSchema.Click += BtnInitSchema_Click;

        btnSave.Location = new Point(216, 355);
        btnSave.Size = new Size(95, 32);
        btnSave.Text = "Save";
        btnSave.BackColor = UiHelpers.PrimaryGreen;
        btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Click += BtnSave_Click;

        btnCancel.Location = new Point(319, 355);
        btnCancel.Size = new Size(91, 32);
        btnCancel.Text = "Cancel";
        btnCancel.BackColor = Color.LightGray;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.DialogResult = DialogResult.Cancel;

        AcceptButton = btnSave;
        CancelButton = btnCancel;
        ClientSize = new Size(436, 405);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Database Settings";
        BackColor = UiHelpers.CanvasLight;
        Font = new Font("Segoe UI", 9.5F);

        Controls.AddRange(new Control[]
        {
            lblHeader, lblHost, txtHost, lblPort, numPort, lblDatabase, txtDatabase,
            lblUser, txtUser, lblPassword, txtPassword, lblStatus,
            btnTest, btnInitSchema, btnSave, btnCancel
        });

        ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
