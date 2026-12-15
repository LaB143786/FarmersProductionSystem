using FarmersProductionSystem.Data;
using FarmersProductionSystem.Forms;
using FarmersProductionSystem.Models;

namespace FarmersProductionSystem.Controls;

/// <summary>
/// Phase 1: Banana Plantation Plots / Blocks and Banana Crop Plantings CRUD management.
/// </summary>
public sealed class PlotsCropsTab : UserControl
{
    private readonly FarmRepository _repo;
    private readonly Action _onDataChanged;

    private List<Plot> _plots = new();
    private List<Crop> _crops = new();
    private int? _selectedPlotId;
    private int? _selectedCropId;

    // Plot inputs
    private readonly TextBox _txtPlotName = new() { Width = 190 };
    private readonly TextBox _txtLocation = new() { Width = 190 };
    private readonly NumericUpDown _numArea = new() { DecimalPlaces = 2, Maximum = 100000, Width = 110 };
    private readonly TextBox _txtSoil = new() { Width = 150 };
    private readonly TextBox _txtPlotNotes = new() { Width = 190 };
    private readonly DataGridView _gridPlots = new() { Dock = DockStyle.Fill };

    // Banana Crop inputs
    private readonly ComboBox _cboPlot = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
    private readonly TextBox _txtCropName = new() { Width = 180, Text = "Banana" };
    private readonly ComboBox _cboVariety = new() { DropDownStyle = ComboBoxStyle.DropDown, Width = 180 };
    private readonly DateTimePicker _dtpPlanted = new() { Format = DateTimePickerFormat.Short, Width = 120 };
    private readonly CheckBox _chkHasExpected = new() { Text = "Expected:", AutoSize = true, Checked = true };
    private readonly DateTimePicker _dtpExpected = new() { Format = DateTimePickerFormat.Short, Width = 120 };
    private readonly ComboBox _cboStatus = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
    private readonly TextBox _txtCropNotes = new() { Width = 180 };
    private readonly ComboBox _cboFilterStatus = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120 };
    private readonly TextBox _txtSearchCrop = new() { Width = 180, PlaceholderText = "Search banana variety or block..." };
    private readonly DataGridView _gridCrops = new() { Dock = DockStyle.Fill };

    public PlotsCropsTab(FarmRepository repo, Action onDataChanged)
    {
        _repo = repo;
        _onDataChanged = onDataChanged;
        BackColor = UiHelpers.CanvasLight;
        Padding = new Padding(10);

        _cboVariety.Items.AddRange(BananaSeedData.BananaVarieties.Cast<object>().ToArray());
        _cboVariety.SelectedIndex = 0;

        _cboStatus.Items.AddRange(new object[] { "Planned", "Growing", "Ratoon", "Harvested", "Failed" });
        _cboStatus.SelectedIndex = 1;

        _cboFilterStatus.Items.AddRange(new object[] { "All", "Planned", "Growing", "Ratoon", "Harvested", "Failed" });
        _cboFilterStatus.SelectedIndex = 0;
        _cboFilterStatus.SelectedIndexChanged += (_, _) => BindCropGrid();
        _txtSearchCrop.TextChanged += (_, _) => BindCropGrid();
        _chkHasExpected.CheckedChanged += (_, _) => _dtpExpected.Enabled = _chkHasExpected.Checked;

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 285
        };

        split.Panel1.Controls.Add(BuildPlotsSection());
        split.Panel2.Controls.Add(BuildCropsSection());
        Controls.Add(split);
    }

    private Control BuildPlotsSection()
    {
        var group = new GroupBox
        {
            Text = "Phase 1A: Banana Plantation Blocks / Plots",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = UiHelpers.HeaderGreen,
            Padding = new Padding(8)
        };

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 340F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        var form = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            AutoScroll = true,
            Font = new Font("Segoe UI", 9F)
        };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105F));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        AddFormRow(form, 0, "Block / Plot *:", _txtPlotName);
        AddFormRow(form, 1, "Sector / Loc:", _txtLocation);
        AddFormRow(form, 2, "Area (ha):", _numArea);
        AddFormRow(form, 3, "Soil Type:", _txtSoil);
        AddFormRow(form, 4, "Notes:", _txtPlotNotes);

        var btnBar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Margin = new Padding(0, 6, 0, 0) };
        var btnAdd = UiHelpers.CreateButton("Add Plot", UiHelpers.PrimaryGreen, 90);
        var btnUpdate = UiHelpers.CreateButton("Update", UiHelpers.SecondarySlate, 80);
        var btnDelete = UiHelpers.CreateButton("Delete", UiHelpers.DangerRed, 75);
        var btnClear = UiHelpers.CreateButton("Clear", Color.Gray, 65);

        btnAdd.Click += (_, _) => SavePlot(isNew: true);
        btnUpdate.Click += (_, _) => SavePlot(isNew: false);
        btnDelete.Click += (_, _) => DeletePlot();
        btnClear.Click += (_, _) => ClearPlotForm();

        btnBar.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });
        form.Controls.Add(btnBar, 0, 5);
        form.SetColumnSpan(btnBar, 2);

        UiHelpers.StyleGrid(_gridPlots);
        _gridPlots.SelectionChanged += (_, _) => LoadSelectedPlot();

        layout.Controls.Add(form, 0, 0);
        layout.Controls.Add(_gridPlots, 1, 0);
        group.Controls.Add(layout);
        return group;
    }

    private Control BuildCropsSection()
    {
        var group = new GroupBox
        {
            Text = "Phase 1B: Banana Crop Plantings",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = UiHelpers.HeaderGreen,
            Padding = new Padding(8)
        };

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 340F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        var form = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            AutoScroll = true,
            Font = new Font("Segoe UI", 9F)
        };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105F));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        AddFormRow(form, 0, "Block / Plot *:", _cboPlot);
        AddFormRow(form, 1, "Crop Name *:", _txtCropName);
        AddFormRow(form, 2, "Variety *:", _cboVariety);
        AddFormRow(form, 3, "Planted Date:", _dtpPlanted);

        form.Controls.Add(_chkHasExpected, 0, 4);
        form.Controls.Add(_dtpExpected, 1, 4);

        AddFormRow(form, 5, "Status:", _cboStatus);
        AddFormRow(form, 6, "Notes:", _txtCropNotes);

        var btnBar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Margin = new Padding(0, 6, 0, 0) };
        var btnAdd = UiHelpers.CreateButton("Add Banana", UiHelpers.PrimaryGreen, 95);
        var btnUpdate = UiHelpers.CreateButton("Update", UiHelpers.SecondarySlate, 80);
        var btnDelete = UiHelpers.CreateButton("Delete", UiHelpers.DangerRed, 75);
        var btnClear = UiHelpers.CreateButton("Clear", Color.Gray, 60);

        btnAdd.Click += (_, _) => SaveCrop(isNew: true);
        btnUpdate.Click += (_, _) => SaveCrop(isNew: false);
        btnDelete.Click += (_, _) => DeleteCrop();
        btnClear.Click += (_, _) => ClearCropForm();

        btnBar.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });
        form.Controls.Add(btnBar, 0, 7);
        form.SetColumnSpan(btnBar, 2);

        var rightPanel = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
        rightPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rightPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var filterBar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Font = new Font("Segoe UI", 9F) };
        filterBar.Controls.Add(new Label { Text = "Status:", AutoSize = true, Margin = new Padding(0, 6, 4, 0) });
        filterBar.Controls.Add(_cboFilterStatus);
        filterBar.Controls.Add(new Label { Text = "Search:", AutoSize = true, Margin = new Padding(12, 6, 4, 0) });
        filterBar.Controls.Add(_txtSearchCrop);

        UiHelpers.StyleGrid(_gridCrops);
        _gridCrops.SelectionChanged += (_, _) => LoadSelectedCrop();

        rightPanel.Controls.Add(filterBar, 0, 0);
        rightPanel.Controls.Add(_gridCrops, 0, 1);

        layout.Controls.Add(form, 0, 0);
        layout.Controls.Add(rightPanel, 1, 0);
        group.Controls.Add(layout);
        return group;
    }

    private static void AddFormRow(TableLayoutPanel panel, int row, string label, Control input)
    {
        panel.Controls.Add(new Label
        {
            Text = label,
            AutoSize = true,
            Margin = new Padding(2, 6, 4, 2)
        }, 0, row);
        panel.Controls.Add(input, 1, row);
    }

    public void BindData(List<Plot> plots, List<Crop> crops)
    {
        _plots = plots;
        _crops = crops;

        _gridPlots.DataSource = _plots.Select(p => new
        {
            p.PlotId,
            Plot = p.PlotName,
            p.Location,
            AreaHa = p.AreaHectares.ToString("N2"),
            Soil = p.SoilType,
            p.Notes
        }).ToList();

        _cboPlot.DataSource = null;
        _cboPlot.DataSource = _plots.ToList();
        _cboPlot.DisplayMember = nameof(Plot.PlotName);
        _cboPlot.ValueMember = nameof(Plot.PlotId);

        BindCropGrid();
    }

    private void BindCropGrid()
    {
        string statusFilter = _cboFilterStatus.SelectedItem?.ToString() ?? "All";
        string term = _txtSearchCrop.Text.Trim();

        var filtered = _crops.Where(c =>
            (statusFilter == "All" || string.Equals(c.Status, statusFilter, StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrEmpty(term) ||
             c.CropName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
             c.PlotName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
             c.Variety.Contains(term, StringComparison.OrdinalIgnoreCase)))
            .Select(c => new
            {
                c.CropId,
                Plot = c.PlotName,
                Crop = c.CropName,
                c.Variety,
                Planted = c.PlantedDate.ToString("yyyy-MM-dd"),
                ExpectedHarvest = c.ExpectedHarvestDate?.ToString("yyyy-MM-dd") ?? "-",
                c.Status,
                c.Notes
            }).ToList();

        _gridCrops.DataSource = filtered;
    }

    private void LoadSelectedPlot()
    {
        if (_gridPlots.CurrentRow == null || _gridPlots.CurrentRow.Cells["PlotId"]?.Value is not int id)
        {
            return;
        }

        var plot = _plots.FirstOrDefault(p => p.PlotId == id);
        if (plot == null) return;

        _selectedPlotId = plot.PlotId;
        _txtPlotName.Text = plot.PlotName;
        _txtLocation.Text = plot.Location;
        _numArea.Value = Math.Clamp(plot.AreaHectares, _numArea.Minimum, _numArea.Maximum);
        _txtSoil.Text = plot.SoilType;
        _txtPlotNotes.Text = plot.Notes;
    }

    private void LoadSelectedCrop()
    {
        if (_gridCrops.CurrentRow == null || _gridCrops.CurrentRow.Cells["CropId"]?.Value is not int id)
        {
            return;
        }

        var crop = _crops.FirstOrDefault(c => c.CropId == id);
        if (crop == null) return;

        _selectedCropId = crop.CropId;
        _cboPlot.SelectedValue = crop.PlotId;
        _txtCropName.Text = crop.CropName;
        _cboVariety.Text = crop.Variety;
        _dtpPlanted.Value = crop.PlantedDate;
        _chkHasExpected.Checked = crop.ExpectedHarvestDate.HasValue;
        if (crop.ExpectedHarvestDate.HasValue)
        {
            _dtpExpected.Value = crop.ExpectedHarvestDate.Value;
        }
        _cboStatus.SelectedItem = crop.Status;
        _txtCropNotes.Text = crop.Notes;
    }

    private void SavePlot(bool isNew)
    {
        if (string.IsNullOrWhiteSpace(_txtPlotName.Text))
        {
            UiHelpers.ShowWarning(this, "Block / Plot Name is required.");
            return;
        }

        if (!isNew && !_selectedPlotId.HasValue)
        {
            UiHelpers.ShowWarning(this, "Select a plot from the table first.");
            return;
        }

        var plot = new Plot
        {
            PlotId = _selectedPlotId ?? 0,
            PlotName = _txtPlotName.Text,
            Location = _txtLocation.Text,
            AreaHectares = _numArea.Value,
            SoilType = _txtSoil.Text,
            Notes = _txtPlotNotes.Text
        };

        try
        {
            if (isNew) _repo.AddPlot(plot);
            else _repo.UpdatePlot(plot);
            ClearPlotForm();
            _onDataChanged();
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(this, "Plot Error", ex);
        }
    }

    private void DeletePlot()
    {
        if (!_selectedPlotId.HasValue)
        {
            UiHelpers.ShowWarning(this, "Select a plot to delete.");
            return;
        }

        if (!UiHelpers.ConfirmDelete(this, $"plot '{_txtPlotName.Text}'")) return;

        try
        {
            _repo.DeletePlot(_selectedPlotId.Value);
            ClearPlotForm();
            _onDataChanged();
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(this, "Delete Plot Error (ensure no banana plantings still reference this plot)", ex);
        }
    }

    private void SaveCrop(bool isNew)
    {
        if (_cboPlot.SelectedValue is not int plotId)
        {
            UiHelpers.ShowWarning(this, "Create and select a Plot first.");
            return;
        }

        if (string.IsNullOrWhiteSpace(_txtCropName.Text))
        {
            UiHelpers.ShowWarning(this, "Crop Name is required.");
            return;
        }

        if (!isNew && !_selectedCropId.HasValue)
        {
            UiHelpers.ShowWarning(this, "Select a banana planting from the table first.");
            return;
        }

        var crop = new Crop
        {
            CropId = _selectedCropId ?? 0,
            PlotId = plotId,
            CropName = _txtCropName.Text,
            Variety = _cboVariety.Text,
            PlantedDate = _dtpPlanted.Value.Date,
            ExpectedHarvestDate = _chkHasExpected.Checked ? _dtpExpected.Value.Date : null,
            Status = _cboStatus.SelectedItem?.ToString() ?? "Growing",
            Notes = _txtCropNotes.Text
        };

        try
        {
            if (isNew) _repo.AddCrop(crop);
            else _repo.UpdateCrop(crop);
            ClearCropForm();
            _onDataChanged();
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(this, "Banana Planting Error", ex);
        }
    }

    private void DeleteCrop()
    {
        if (!_selectedCropId.HasValue)
        {
            UiHelpers.ShowWarning(this, "Select a banana planting to delete.");
            return;
        }

        if (!UiHelpers.ConfirmDelete(this, $"banana planting '{_txtCropName.Text} ({_cboVariety.Text})'")) return;

        try
        {
            _repo.DeleteCrop(_selectedCropId.Value);
            ClearCropForm();
            _onDataChanged();
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(this, "Delete Planting Error (ensure no harvests still reference this planting)", ex);
        }
    }

    private void ClearPlotForm()
    {
        _selectedPlotId = null;
        _txtPlotName.Clear();
        _txtLocation.Clear();
        _numArea.Value = 0;
        _txtSoil.Clear();
        _txtPlotNotes.Clear();
    }

    private void ClearCropForm()
    {
        _selectedCropId = null;
        _txtCropName.Text = "Banana";
        _cboVariety.SelectedIndex = 0;
        _dtpPlanted.Value = DateTime.Today;
        _chkHasExpected.Checked = true;
        _dtpExpected.Value = DateTime.Today.AddMonths(9);
        _cboStatus.SelectedIndex = 1;
        _txtCropNotes.Clear();
    }
}
