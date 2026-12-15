using FarmersProductionSystem.Data;
using FarmersProductionSystem.Forms;
using FarmersProductionSystem.Models;

namespace FarmersProductionSystem.Controls;

/// <summary>
/// Phase 2: Banana Harvest Production Logs CRUD with planting filtering and live yield totals.
/// </summary>
public sealed class HarvestsTab : UserControl
{
    private readonly FarmRepository _repo;
    private readonly Action _onDataChanged;

    private List<Crop> _crops = new();
    private List<HarvestLog> _harvests = new();
    private int? _selectedHarvestId;

    private readonly ComboBox _cboCrop = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
    private readonly DateTimePicker _dtpHarvestDate = new() { Format = DateTimePickerFormat.Short, Width = 130 };
    private readonly NumericUpDown _numQuantityKg = new() { DecimalPlaces = 2, Maximum = 10000000, Width = 140 };
    private readonly ComboBox _cboGrade = new() { DropDownStyle = ComboBoxStyle.DropDown, Width = 175 };
    private readonly TextBox _txtNotes = new() { Width = 220, Multiline = true, Height = 58 };
    private readonly ComboBox _cboFilterCrop = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 240 };
    private readonly Label _lblFilteredTotal = new() { AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = UiHelpers.HeaderGreen };
    private readonly DataGridView _gridHarvests = new() { Dock = DockStyle.Fill };

    public HarvestsTab(FarmRepository repo, Action onDataChanged)
    {
        _repo = repo;
        _onDataChanged = onDataChanged;
        BackColor = UiHelpers.CanvasLight;
        Padding = new Padding(12);

        _cboGrade.Items.AddRange(new object[]
        {
            "Class A (Export)",
            "Class B (Domestic)",
            "Class C (Processing / Reject)",
            "Organic / Premium"
        });
        _cboGrade.SelectedIndex = 0;

        _cboFilterCrop.SelectedIndexChanged += (_, _) => BindGrid();

        var group = new GroupBox
        {
            Text = "Phase 2: Banana Harvest Production Logs",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = UiHelpers.HeaderGreen,
            Padding = new Padding(10)
        };

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 365F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        var form = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            AutoScroll = true,
            Font = new Font("Segoe UI", 9F)
        };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        AddRow(form, 0, "Banana Planting *:", _cboCrop);
        AddRow(form, 1, "Harvest Date:", _dtpHarvestDate);
        AddRow(form, 2, "Quantity (kg) *:", _numQuantityKg);
        AddRow(form, 3, "Quality Grade:", _cboGrade);
        AddRow(form, 4, "Notes / Bunches:", _txtNotes);

        var btnBar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Margin = new Padding(0, 8, 0, 0) };
        var btnAdd = UiHelpers.CreateButton("Log Harvest", UiHelpers.PrimaryGreen, 105);
        var btnUpdate = UiHelpers.CreateButton("Update", UiHelpers.SecondarySlate, 80);
        var btnDelete = UiHelpers.CreateButton("Delete", UiHelpers.DangerRed, 75);
        var btnClear = UiHelpers.CreateButton("Clear", Color.Gray, 65);

        btnAdd.Click += (_, _) => SaveHarvest(isNew: true);
        btnUpdate.Click += (_, _) => SaveHarvest(isNew: false);
        btnDelete.Click += (_, _) => DeleteHarvest();
        btnClear.Click += (_, _) => ClearForm();

        btnBar.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });
        form.Controls.Add(btnBar, 0, 5);
        form.SetColumnSpan(btnBar, 2);

        var rightPanel = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
        rightPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rightPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var topBar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Font = new Font("Segoe UI", 9F) };
        topBar.Controls.Add(new Label { Text = "Filter by Banana Block:", AutoSize = true, Margin = new Padding(0, 6, 4, 0) });
        topBar.Controls.Add(_cboFilterCrop);
        _lblFilteredTotal.Margin = new Padding(16, 6, 0, 0);
        topBar.Controls.Add(_lblFilteredTotal);

        UiHelpers.StyleGrid(_gridHarvests);
        _gridHarvests.SelectionChanged += (_, _) => LoadSelectedHarvest();

        rightPanel.Controls.Add(topBar, 0, 0);
        rightPanel.Controls.Add(_gridHarvests, 0, 1);

        layout.Controls.Add(form, 0, 0);
        layout.Controls.Add(rightPanel, 1, 0);
        group.Controls.Add(layout);
        Controls.Add(group);
    }

    private static void AddRow(TableLayoutPanel panel, int row, string label, Control input)
    {
        panel.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(2, 6, 4, 2) }, 0, row);
        panel.Controls.Add(input, 1, row);
    }

    public void BindData(List<Crop> crops, List<HarvestLog> harvests)
    {
        _crops = crops;
        _harvests = harvests;

        _cboCrop.DataSource = null;
        _cboCrop.DataSource = _crops.ToList();
        _cboCrop.DisplayMember = nameof(Crop.DisplayLabel);
        _cboCrop.ValueMember = nameof(Crop.CropId);

        int prevFilterId = _cboFilterCrop.SelectedItem is FilterChoice fc ? fc.CropId : 0;
        var filterChoices = new List<FilterChoice> { new(0, "All Banana Plantings") };
        filterChoices.AddRange(_crops.Select(c => new FilterChoice(c.CropId, c.DisplayLabel)));

        _cboFilterCrop.DataSource = filterChoices;
        _cboFilterCrop.DisplayMember = nameof(FilterChoice.Label);
        _cboFilterCrop.ValueMember = nameof(FilterChoice.CropId);
        var match = filterChoices.FirstOrDefault(f => f.CropId == prevFilterId);
        if (match != null) _cboFilterCrop.SelectedItem = match;

        BindGrid();
    }

    private void BindGrid()
    {
        int cropFilterId = _cboFilterCrop.SelectedItem is FilterChoice fc ? fc.CropId : 0;
        var filtered = _harvests
            .Where(h => cropFilterId == 0 || h.CropId == cropFilterId)
            .ToList();

        _gridHarvests.DataSource = filtered.Select(h => new
        {
            h.HarvestId,
            Date = h.HarvestDate.ToString("yyyy-MM-dd"),
            Plot = h.PlotName,
            Banana = h.CropName,
            QuantityKg = h.QuantityKg.ToString("N2"),
            Grade = h.QualityGrade,
            h.Notes
        }).ToList();

        decimal totalKg = filtered.Sum(h => h.QuantityKg);
        _lblFilteredTotal.Text = $"Entries: {filtered.Count}   |   Total Banana Yield: {totalKg:N2} kg";
    }

    private void LoadSelectedHarvest()
    {
        if (_gridHarvests.CurrentRow == null || _gridHarvests.CurrentRow.Cells["HarvestId"]?.Value is not int id)
        {
            return;
        }

        var item = _harvests.FirstOrDefault(h => h.HarvestId == id);
        if (item == null) return;

        _selectedHarvestId = item.HarvestId;
        _cboCrop.SelectedValue = item.CropId;
        _dtpHarvestDate.Value = item.HarvestDate;
        _numQuantityKg.Value = Math.Clamp(item.QuantityKg, _numQuantityKg.Minimum, _numQuantityKg.Maximum);
        _cboGrade.Text = item.QualityGrade;
        _txtNotes.Text = item.Notes;
    }

    private void SaveHarvest(bool isNew)
    {
        if (_cboCrop.SelectedValue is not int cropId)
        {
            UiHelpers.ShowWarning(this, "Create a Banana Crop Planting first.");
            return;
        }

        if (_numQuantityKg.Value <= 0)
        {
            UiHelpers.ShowWarning(this, "Harvest Quantity (kg) must be greater than 0.");
            return;
        }

        if (!isNew && !_selectedHarvestId.HasValue)
        {
            UiHelpers.ShowWarning(this, "Select a harvest log from the table first.");
            return;
        }

        var log = new HarvestLog
        {
            HarvestId = _selectedHarvestId ?? 0,
            CropId = cropId,
            HarvestDate = _dtpHarvestDate.Value.Date,
            QuantityKg = _numQuantityKg.Value,
            QualityGrade = string.IsNullOrWhiteSpace(_cboGrade.Text) ? "Class A (Export)" : _cboGrade.Text,
            Notes = _txtNotes.Text
        };

        try
        {
            if (isNew) _repo.AddHarvestLog(log);
            else _repo.UpdateHarvestLog(log);
            ClearForm();
            _onDataChanged();
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(this, "Harvest Log Error", ex);
        }
    }

    private void DeleteHarvest()
    {
        if (!_selectedHarvestId.HasValue)
        {
            UiHelpers.ShowWarning(this, "Select a harvest log to delete.");
            return;
        }

        if (!UiHelpers.ConfirmDelete(this, $"harvest log #{_selectedHarvestId.Value}")) return;

        try
        {
            _repo.DeleteHarvestLog(_selectedHarvestId.Value);
            ClearForm();
            _onDataChanged();
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(this, "Delete Harvest Error", ex);
        }
    }

    private void ClearForm()
    {
        _selectedHarvestId = null;
        _dtpHarvestDate.Value = DateTime.Today;
        _numQuantityKg.Value = 0;
        _cboGrade.SelectedIndex = 0;
        _txtNotes.Clear();
    }

    private sealed record FilterChoice(int CropId, string Label);
}
