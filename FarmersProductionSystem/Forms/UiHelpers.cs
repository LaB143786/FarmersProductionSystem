namespace FarmersProductionSystem.Forms;

/// <summary>
/// Shared WinForms styling, grid setup, and validation helpers.
/// </summary>
internal static class UiHelpers
{
    public static readonly Color HeaderGreen = Color.FromArgb(27, 67, 50);
    public static readonly Color PrimaryGreen = Color.FromArgb(45, 106, 79);
    public static readonly Color SecondarySlate = Color.FromArgb(73, 80, 87);
    public static readonly Color DangerRed = Color.FromArgb(186, 45, 45);
    public static readonly Color AmberWarn = Color.FromArgb(180, 110, 20);
    public static readonly Color CanvasLight = Color.FromArgb(244, 247, 245);
    public static readonly Color CardBg = Color.White;
    public static readonly Color BorderGray = Color.FromArgb(216, 226, 220);

    public static Button CreateButton(string text, Color backColor, int width = 105)
    {
        var btn = new Button
        {
            Text = text,
            BackColor = backColor,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Size = new Size(width, 32),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }

    public static void StyleGrid(DataGridView grid)
    {
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly = true;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.RowHeadersVisible = false;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = BorderGray;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersHeight = 34;
        grid.RowTemplate.Height = 28;
        grid.Font = new Font("Segoe UI", 9.25F);

        grid.ColumnHeadersDefaultCellStyle.BackColor = HeaderGreen;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);

        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(216, 243, 220);
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 40, 28);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 251, 249);
    }

    public static Panel CreateKpiCard(string title, out Label valueLabel, Color accentColor)
    {
        var card = new Panel
        {
            BackColor = CardBg,
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(6),
            Padding = new Padding(12, 10, 12, 10),
            MinimumSize = new Size(175, 84)
        };

        var bar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 5,
            BackColor = accentColor
        };

        var titleLbl = new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 22,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = SecondarySlate,
            Padding = new Padding(8, 0, 0, 0)
        };

        valueLabel = new Label
        {
            Text = "0",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 14.5F, FontStyle.Bold),
            ForeColor = HeaderGreen,
            Padding = new Padding(8, 4, 0, 0),
            TextAlign = ContentAlignment.MiddleLeft
        };

        card.Controls.Add(valueLabel);
        card.Controls.Add(titleLbl);
        card.Controls.Add(bar);
        return card;
    }

    public static bool ConfirmDelete(IWin32Window owner, string itemDescription) =>
        MessageBox.Show(
            owner,
            $"Are you sure you want to delete {itemDescription}?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning) == DialogResult.Yes;

    public static void ShowError(IWin32Window owner, string title, Exception ex) =>
        MessageBox.Show(owner, $"{ex.Message}", title, MessageBoxButtons.OK, MessageBoxIcon.Error);

    public static void ShowWarning(IWin32Window owner, string message) =>
        MessageBox.Show(owner, message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void ShowInfo(IWin32Window owner, string message) =>
        MessageBox.Show(owner, message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
}
