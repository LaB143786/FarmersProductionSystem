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
            Host = currentSettings.Host,
            Port = currentSettings.Port,
            Database = currentSettings.Database,
            Username = currentSettings.Username,
            Password = currentSettings.Password
        };

        txtHost.Text = Settings.Host;
        numPort.Value = Math.Clamp(Settings.Port, 1u, 65535u);
        txtDatabase.Text = Settings.Database;
        txtUser.Text = Settings.Username;
        txtPassword.Text = Settings.Password;
    }

    private DbSettings ReadFromInputs() => new()
    {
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
            lblStatus.Text = $"Schema created/verified in '{candidate.Database}'.";
        }
        catch (Exception ex)
        {
            lblStatus.ForeColor = UiHelpers.DangerRed;
            lblStatus.Text = $"Schema init failed: {ex.Message}";
        }
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        var candidate = ReadFromInputs();
        if (string.IsNullOrWhiteSpace(candidate.Host) || string.IsNullOrWhiteSpace(candidate.Database))
        {
            UiHelpers.ShowWarning(this, "Host and Database Name are required.");
            return;
        }

        Settings = candidate;
        DbSettingsStore.Save(Settings);
        DialogResult = DialogResult.OK;
        Close();
    }
}
