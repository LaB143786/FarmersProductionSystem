using FarmersProductionSystem.Data;
using FarmersProductionSystem.Services;

namespace FarmersProductionSystem.Forms;

/// <summary>
/// One form for BOTH Log In and Create Account (toggle with the gold button).
/// On successful login: DialogResult.OK with UserId / UserName set.
/// </summary>
public partial class LoginForm : Form
{
    private static readonly Color Navy = Color.FromArgb(22, 42, 77);
    private static readonly Color Gold = Color.FromArgb(217, 168, 38);
    private static readonly Color Cream = Color.FromArgb(245, 241, 230);

    private bool _signUpMode;

    private readonly Label _title = new();
    private readonly Label _lblId = MakeLabel("ID Number");
    private readonly Label _lblName = MakeLabel("Full Name");
    private readonly Label _lblPass = MakeLabel("Password");
    private readonly Label _lblConfirm = MakeLabel("Confirm Password");
    private readonly TextBox _txtId = MakeBox(false);
    private readonly TextBox _txtName = MakeBox(false);
    private readonly TextBox _txtPass = MakeBox(true);
    private readonly TextBox _txtConfirm = MakeBox(true);
    private readonly Button _btnPrimary = new();
    private readonly Button _btnToggle = new();
    private readonly Button _btnSettings = new();

    public int UserId { get; private set; }
    public string UserName { get; private set; } = "";

    public LoginForm()
    {
        InitializeComponent();

        Text = "FarmersProductionSystem - Login";
        ClientSize = new Size(635, 560);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Cream;

        // Header
        var header = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Navy };
        header.Controls.Add(new Label
        {
            Text = "Banana Plantation Management System",
            ForeColor = Color.Gold,
            Font = new Font("Segoe UI", 11F),
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Bottom,
            Height = 28
        });
        header.Controls.Add(new Label
        {
            Text = "FarmersProductionSystem",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill
        });
        Controls.Add(header);

        _title.ForeColor = Navy;
        _title.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        _title.TextAlign = ContentAlignment.MiddleCenter;
        _title.Bounds = new Rectangle(0, 110, ClientSize.Width, 55);
        Controls.Add(_title);

        foreach (Control c in new Control[] { _lblId, _txtId, _lblName, _txtName,
                                              _lblPass, _txtPass, _lblConfirm, _txtConfirm })
            Controls.Add(c);

        StyleButton(_btnPrimary, Navy, Color.White, 13F);
        StyleButton(_btnToggle, Gold, Navy, 11F);
        StyleButton(_btnSettings, Color.Gainsboro, Navy, 9F);
        _btnSettings.Text = "SQL / Database Settings";

        _btnPrimary.Click += (_, _) => { if (_signUpMode) DoRegister(); else DoLogin(); };
        _btnToggle.Click += (_, _) => { _signUpMode = !_signUpMode; ApplyMode(); };
        _btnSettings.Click += (_, _) =>
        {
            // FIX: DbSettingsForm requires the current settings in its constructor
            using var f = new DbSettingsForm(DbSettingsStore.Load());   // <-- rename Load if your method differs
            f.ShowDialog(this);
        };

        ApplyMode();
    }

    // ---------- UI helpers ----------
    private static Label MakeLabel(string text) => new()
    {
        Text = text,
        ForeColor = Navy,
        AutoSize = true,
        Font = new Font("Segoe UI", 11F, FontStyle.Bold)
    };

    private static TextBox MakeBox(bool password) => new()
    {
        Width = 370,
        Font = new Font("Segoe UI", 12F),
        UseSystemPasswordChar = password
    };

    private void StyleButton(Button b, Color back, Color fore, float size)
    {
        b.BackColor = back; b.ForeColor = fore;
        b.Font = new Font("Segoe UI", size, FontStyle.Bold);
        b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderSize = 0;
        b.Cursor = Cursors.Hand;
        Controls.Add(b);
    }

    /// <summary>Shows/hides fields and re-positions everything for the current mode.</summary>
    private void ApplyMode()
    {
        int x = (ClientSize.Width - 370) / 2;
        int y = 175;

        _title.Text = _signUpMode ? "Create Account" : "Welcome Back!";
        Text = _signUpMode ? "FarmersProductionSystem - Create Account"
                           : "FarmersProductionSystem - Login";

        void Place(Label l, TextBox t, bool visible)
        {
            l.Visible = t.Visible = visible;
            if (!visible) return;
            l.Location = new Point(x, y);
            t.Location = new Point(x, y + 26);
            y += 72;
        }

        Place(_lblId, _txtId, true);
        Place(_lblName, _txtName, _signUpMode);
        Place(_lblPass, _txtPass, true);
        Place(_lblConfirm, _txtConfirm, _signUpMode);

        _btnPrimary.Text = _signUpMode ? "CREATE ACCOUNT" : "LOG IN";
        _btnPrimary.Bounds = new Rectangle(x, y + 5, 370, 45);

        _btnToggle.Text = _signUpMode ? "BACK TO LOG IN" : "CREATE NEW ACCOUNT";
        _btnToggle.Bounds = new Rectangle(x, y + 60, 370, 38);

        _btnSettings.Bounds = new Rectangle(x + 85, y + 112, 200, 28);

        ClientSize = new Size(ClientSize.Width, y + 155);
        AcceptButton = _btnPrimary;            // Enter key
        _txtPass.Clear(); _txtConfirm.Clear();
        _txtId.Focus();
    }

    // ---------- Actions ----------
    private void DoLogin()
    {
        RunBusy(() =>
        {
            var settings = DbSettingsStore.Load();   // <-- rename if your method has a different name
            var r = new AuthService(settings).Login(_txtId.Text, _txtPass.Text);

            if (!r.Ok)
            {
                MessageBox.Show(this, r.Message, "Login failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtPass.SelectAll(); _txtPass.Focus();
                return;
            }

            UserId = r.UserId;
            UserName = r.Name;
            DialogResult = DialogResult.OK;
            Close();
        });
    }

    private void DoRegister()
    {
        if (_txtPass.Text != _txtConfirm.Text)
        {
            MessageBox.Show(this, "Passwords do not match.", "Create account",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        RunBusy(() =>
        {
            var settings = DbSettingsStore.Load();   // <-- rename if your method has a different name
            var (ok, msg) = new AuthService(settings)
                .Register(_txtId.Text, _txtName.Text, _txtPass.Text);

            MessageBox.Show(this, msg, "Create account",
                MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok)
            {
                string id = _txtId.Text.Trim();
                _signUpMode = false;
                ApplyMode();
                _txtId.Text = id;
                _txtPass.Focus();
            }
        });
    }

    private void RunBusy(Action action)
    {
        _btnPrimary.Enabled = false;
        Cursor = Cursors.WaitCursor;
        try { action(); }
        finally { Cursor = Cursors.Default; _btnPrimary.Enabled = true; }
    }
}