using FarmersProductionSystem.Data;
using FarmersProductionSystem.Models;

namespace FarmersProductionSystem.Forms;

public partial class DbSettingsForm : Form
{
    public DbSettings Settings { get; private set; }

    public DbSettingsForm(DbSettings currentSettings)
    {
        InitializeComponent();
        Settings = new DbSettings
        {
            StorageMode = currentSettings.StorageMode,
            LocalDatabasePath = DbSettingsStore.ResolveLocalDatabasePath(currentSettings),
            Host = currentSettings.Host,
            Port = currentSettings.Port,
            Database = currentSettings.Database,
            Username = currentSettings.Username,
            Password = currentSettings.Password
        };

        cboStorageMode.SelectedItem = Settings.IsLocalMode ? "Local" : "MySQL";
        txtLocalPath.Text = Settings.LocalDatabasePath;
        txtHost.Text = Settings.Host;
        numPort.Value = Math.Clamp(Settings.Port, 1u, 65535u);
        txtDatabase.Text = Settings.Database;
        txtUser.Text = Settings.Username;
        txtPassword.Text = Settings.Password;

        UpdateModeFieldStates();
    }

    private void CboStorageMode_SelectedIndexChanged(object? sender, EventArgs e) =>
        UpdateModeFieldStates();

    private void UpdateModeFieldStates()
    {
        bool isLocal = !string.Equals(cboStorageMode.SelectedItem?.ToString(), "MySQL", StringComparison.OrdinalIgnoreCase);
        txtLocalPath.Enabled = isLocal;
        btnBrowseLocal.Enabled = isLocal;

        txtHost.Enabled = !isLocal;
        numPort.Enabled = !isLocal;
        txtDatabase.Enabled = !isLocal;
        txtUser.Enabled = !isLocal;
        txtPassword.Enabled = !isLocal;
    }

    private void BtnBrowseLocal_Click(object? sender, EventArgs e)
    {
        using var sfd = new SaveFileDialog
        {
            Title = "Choose Local Banana Plantation Database File",
            Filter = "JSON Database (*.json)|*.json",
            FileName = "banana_plantation_db.json",
            OverwritePrompt = false
        };

        if (sfd.ShowDialog(this) == DialogResult.OK)
        {
            txtLocalPath.Text = sfd.FileName;
        }
    }

    private DbSettings ReadFromInputs() => new()
    {
        StorageMode = cboStorageMode.SelectedItem?.ToString() ?? "Local",
        LocalDatabasePath = txtLocalPath.Text.Trim(),
        Host = txtHost.Text.Trim(),
        Port = (uint)numPort.Value,
        Database = txtDatabase.Text.Trim(),
        Username = txtUser.Text.Trim(),
        Password = txtPassword.Text
    };

    private void BtnTest_Click(object? sender, EventArgs e)
    {
        var candidate = ReadFromInputs();
        if (DatabaseInitializer.TryTestConnection(candidate, out string message))
        {
            lblStatus.ForeColor = UiHelpers.PrimaryGreen;
            lblStatus.Text = message;
        }
        else
        {
            lblStatus.ForeColor = UiHelpers.DangerRed;
            lblStatus.Text = $"Connection failed: {message}";
        }
    }

    private void BtnInitSchema_Click(object? sender, EventArgs e)
    {
        var candidate = ReadFromInputs();
        try
        {
            DatabaseInitializer.InitializeSchema(candidate);
            lblStatus.ForeColor = UiHelpers.PrimaryGreen;
            lblStatus.Text = candidate.IsLocalMode
                ? $"Local database initialized at '{DbSettingsStore.ResolveLocalDatabasePath(candidate)}'."
                : $"Schema created/verified in MySQL '{candidate.Database}'.";
        }
        catch (Exception ex)
        {
            lblStatus.ForeColor = UiHelpers.DangerRed;
            lblStatus.Text = $"Initialization failed: {ex.Message}";
        }
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        var candidate = ReadFromInputs();
        if (candidate.IsLocalMode && string.IsNullOrWhiteSpace(candidate.LocalDatabasePath))
        {
            candidate.LocalDatabasePath = DbSettingsStore.ResolveDefaultLocalDatabasePath();
        }
        else if (!candidate.IsLocalMode &&
                 (string.IsNullOrWhiteSpace(candidate.Host) || string.IsNullOrWhiteSpace(candidate.Database)))
        {
            UiHelpers.ShowWarning(this, "MySQL Host and Database Name are required.");
            return;
        }

        Settings = candidate;
        DbSettingsStore.Save(Settings);
        DialogResult = DialogResult.OK;
        Close();
    }
}
