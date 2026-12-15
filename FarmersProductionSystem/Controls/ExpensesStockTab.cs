using FarmersProductionSystem.Data;
using FarmersProductionSystem.Forms;
using FarmersProductionSystem.Models;
using FarmersProductionSystem.Services;

namespace FarmersProductionSystem.Controls;

/// <summary>
/// Phase 3: Plantation & Packing Expenses and Packing Facility Stock In / Stock Out management.
/// </summary>
public sealed class ExpensesStockTab : UserControl
{
    private readonly FarmRepository _repo;
    private readonly Action _onDataChanged;

    private List<Plot> _plots = new();
    private List<Crop> _crops = new();
    private List<HarvestLog> _harvests = new();
    private List<Expense> _expenses = new();
    private List<StockMovement> _movements = new();

    private int? _selectedExpenseId;
    private int? _selectedMovementId;

    private readonly Label _lblFinanceBanner = new()
    {
        Dock = DockStyle.Top,
        Height = 34,
        Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
        ForeColor = UiHelpers.HeaderGreen,
        BackColor = Color.FromArgb(233, 242, 237),
        TextAlign = ContentAlignment.MiddleLeft,
        Padding = new Padding(12, 0, 0, 0)
    };

    // Expense inputs (Phase 3A)
    private readonly DateTimePicker _dtpExpDate = new() { Format = DateTimePickerFormat.Short, Width = 120 };
    private readonly ComboBox _cboExpCategory = new() { DropDownStyle = ComboBoxStyle.DropDown, Width = 195 };
    private readonly ComboBox _cboExpPlot = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 195 };
    private readonly ComboBox _cboExpCrop = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 195 };
    private readonly TextBox _txtExpDesc = new() { Width = 195 };
    private readonly NumericUpDown _numExpAmount = new() { DecimalPlaces = 2, Maximum = 100000000, Width = 140 };
    private readonly DataGridView _gridExpenses = new() { Dock = DockStyle.Fill };

    // Stock In / Stock Out inputs (Phase 3B)
    private readonly DateTimePicker _dtpMoveDate = new() { Format = DateTimePickerFormat.Short, Width = 120 };
    private readonly ComboBox _cboMoveType = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120 };
    private readonly ComboBox _cboFacility = new() { DropDownStyle = ComboBoxStyle.DropDown, Width = 205 };
    private readonly ComboBox _cboItemCategory = new() { DropDownStyle = ComboBoxStyle.DropDown, Width = 205 };
    private readonly TextBox _txtItemName = new() { Width = 205 };
    private readonly ComboBox _cboMoveCrop = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 205 };
    private readonly ComboBox _cboMoveHarvest = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 205 };
    private readonly TextBox _txtParty = new() { Width = 205 };
    private readonly NumericUpDown _numMoveQty = new() { DecimalPlaces = 2, Maximum = 10000000, Width = 105 };
    private readonly ComboBox _cboMoveUnit = new() { DropDownStyle = ComboBoxStyle.DropDown, Width = 85 };
    private readonly NumericUpDown _numUnitPrice = new() { DecimalPlaces = 2, Maximum = 1000000, Width = 120 };
    private readonly Label _lblComputedTotal = new() { AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = UiHelpers.PrimaryGreen };
    private readonly TextBox _txtMoveNotes = new() { Width = 205 };

    private readonly ComboBox _cboFilterType = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 115 };
    private readonly ComboBox _cboFilterFacility = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
    private readonly Label _lblMoveSummary = new() { AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = UiHelpers.HeaderGreen };
    private readonly DataGridView _gridMovements = new() { Dock = DockStyle.Fill };

    public ExpensesStockTab(FarmRepository repo, Action onDataChanged)
    {
        _repo = repo;
        _onDataChanged = onDataChanged;
        BackColor = UiHelpers.CanvasLight;
        Padding = new Padding(10);

        _cboExpCategory.Items.AddRange(BananaSeedData.ExpenseCategories.Cast<object>().ToArray());
        _cboExpCategory.SelectedIndex = 0;

        _cboMoveType.Items.AddRange(new object[] { "Stock In", "Stock Out" });
        _cboMoveType.SelectedIndex = 1;

        _cboFacility.Items.AddRange(BananaSeedData.PackingFacilities.Cast<object>().ToArray());
        _cboFacility.SelectedIndex = 0;

        _cboItemCategory.Items.AddRange(new object[]
        {
            "Packed Bananas",
            "Fresh Harvested Bananas",
            "BoM - Packaging Boxes",
            "BoM - EPE Foam",
            "BoM - PE Liner Bag",
            "Farm Supplies"
        });
        _cboItemCategory.SelectedIndex = 0;

        _cboMoveUnit.Items.AddRange(new object[] { "boxes", "kg", "pcs", "bags", "liters", "rolls" });
        _cboMoveUnit.SelectedIndex = 0;

        _cboFilterType.Items.AddRange(new object[] { "All", "Stock In", "Stock Out" });
        _cboFilterType.SelectedIndex = 0;
        _cboFilterType.SelectedIndexChanged += (_, _) => BindMovementGrid();
        _cboFilterFacility.SelectedIndexChanged += (_, _) => BindMovementGrid();

        _numMoveQty.ValueChanged += (_, _) => UpdateComputedTotal();
        _numUnitPrice.ValueChanged += (_, _) => UpdateComputedTotal();
        UpdateComputedTotal();

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 245
        };

        split.Panel1.Controls.Add(BuildExpensesSection());
        split.Panel2.Controls.Add(BuildStockMovementSection());

        Controls.Add(split);
        Controls.Add(_lblFinanceBanner);
    }

    private Control BuildExpensesSection()
    {
        var group = new GroupBox
        {
            Text = "Phase 3A: Banana Plantation & Packing Expenses",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = UiHelpers.HeaderGreen,
            Padding = new Padding(8)
        };

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 360F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        var form = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            AutoScroll = true,
            Font = new Font("Segoe UI", 9F)
        };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        AddRow(form, 0, "Date:", _dtpExpDate);
        AddRow(form, 1, "Category *:", _cboExpCategory);
        AddRow(form, 2, "Plot (opt):", _cboExpPlot);
        AddRow(form, 3, "Crop (opt):", _cboExpCrop);
        AddRow(form, 4, "Description:", _txtExpDesc);
        AddRow(form, 5, "Amount (PHP) *:", _numExpAmount);

        var btnBar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Margin = new Padding(0, 6, 0, 0) };
        var btnAdd = UiHelpers.CreateButton("Add Expense", UiHelpers.PrimaryGreen, 105);
        var btnUpdate = UiHelpers.CreateButton("Update", UiHelpers.SecondarySlate, 75);
        var btnDelete = UiHelpers.CreateButton("Delete", UiHelpers.DangerRed, 70);
        var btnClear = UiHelpers.CreateButton("Clear", Color.Gray, 60);

        btnAdd.Click += (_, _) => SaveExpense(isNew: true);
        btnUpdate.Click += (_, _) => SaveExpense(isNew: false);
        btnDelete.Click += (_, _) => DeleteExpense();
        btnClear.Click += (_, _) => ClearExpenseForm();

        btnBar.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });
        form.Controls.Add(btnBar, 0, 6);
        form.SetColumnSpan(btnBar, 2);

        UiHelpers.StyleGrid(_gridExpenses);
        _gridExpenses.SelectionChanged += (_, _) => LoadSelectedExpense();

        layout.Controls.Add(form, 0, 0);
        layout.Controls.Add(_gridExpenses, 1, 0);
        group.Controls.Add(layout);
        return group;
    }

    private Control BuildStockMovementSection()
    {
        var group = new GroupBox
        {
            Text = "Phase 3B: Packing Facility / Area — Stock In & Stock Out",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = UiHelpers.HeaderGreen,
            Padding = new Padding(8)
        };

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 360F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        var form = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            AutoScroll = true,
            Font = new Font("Segoe UI", 9F)
        };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        var qtyUnitFlow = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0) };
        qtyUnitFlow.Controls.Add(_numMoveQty);
        qtyUnitFlow.Controls.Add(_cboMoveUnit);

        AddRow(form, 0, "Date:", _dtpMoveDate);
        AddRow(form, 1, "Movement *:", _cboMoveType);
        AddRow(form, 2, "Packing Area *:", _cboFacility);
        AddRow(form, 3, "Category:", _cboItemCategory);
        AddRow(form, 4, "Item Name *:", _txtItemName);
        AddRow(form, 5, "Source / Buyer:", _txtParty);
        AddRow(form, 6, "Banana Crop:", _cboMoveCrop);
        AddRow(form, 7, "Harvest Log:", _cboMoveHarvest);
        AddRow(form, 8, "Qty & Unit *:", qtyUnitFlow);
        AddRow(form, 9, "Unit Price:", _numUnitPrice);
        AddRow(form, 10, "Computed Total:", _lblComputedTotal);
        AddRow(form, 11, "Notes:", _txtMoveNotes);

        var btnBar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Margin = new Padding(0, 6, 0, 0) };
        var btnAdd = UiHelpers.CreateButton("Record Stock", UiHelpers.PrimaryGreen, 110);
        var btnUpdate = UiHelpers.CreateButton("Update", UiHelpers.SecondarySlate, 75);
        var btnDelete = UiHelpers.CreateButton("Delete", UiHelpers.DangerRed, 70);
        var btnClear = UiHelpers.CreateButton("Clear", Color.Gray, 60);

        btnAdd.Click += (_, _) => SaveMovement(isNew: true);
        btnUpdate.Click += (_, _) => SaveMovement(isNew: false);
        btnDelete.Click += (_, _) => DeleteMovement();
        btnClear.Click += (_, _) => ClearMovementForm();

        btnBar.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });
        form.Controls.Add(btnBar, 0, 12);
        form.SetColumnSpan(btnBar, 2);

        var rightPanel = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
        rightPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rightPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var filterBar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Font = new Font("Segoe UI", 9F) };
        filterBar.Controls.Add(new Label { Text = "Type:", AutoSize = true, Margin = new Padding(0, 6, 4, 0) });
        filterBar.Controls.Add(_cboFilterType);
        filterBar.Controls.Add(new Label { Text = "Packing Area:", AutoSize = true, Margin = new Padding(10, 6, 4, 0) });
        filterBar.Controls.Add(_cboFilterFacility);
        _lblMoveSummary.Margin = new Padding(12, 6, 0, 0);
        filterBar.Controls.Add(_lblMoveSummary);

        UiHelpers.StyleGrid(_gridMovements);
        _gridMovements.SelectionChanged += (_, _) => LoadSelectedMovement();
        _gridMovements.CellFormatting += GridMovements_CellFormatting;

        rightPanel.Controls.Add(filterBar, 0, 0);
        rightPanel.Controls.Add(_gridMovements, 0, 1);

        layout.Controls.Add(form, 0, 0);
        layout.Controls.Add(rightPanel, 1, 0);
        group.Controls.Add(layout);
        return group;
    }

    private static void AddRow(TableLayoutPanel panel, int row, string label, Control input)
    {
        panel.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(2, 5, 4, 2) }, 0, row);
        panel.Controls.Add(input, 1, row);
    }

    private void UpdateComputedTotal()
    {
        decimal total = Math.Round(_numMoveQty.Value * _numUnitPrice.Value, 2);
        _lblComputedTotal.Text = $"PHP {total:N2}";
    }

    public void BindData(
        List<Plot> plots,
        List<Crop> crops,
        List<HarvestLog> harvests,
        List<Expense> expenses,
        List<StockMovement> movements)
    {
        _plots = plots;
        _crops = crops;
        _harvests = harvests;
        _expenses = expenses;
        _movements = movements;

        var plotChoices = new List<OptionalChoice> { new(null, "(General / None)") };
        plotChoices.AddRange(_plots.Select(p => new OptionalChoice(p.PlotId, p.PlotName)));
        BindChoiceCombo(_cboExpPlot, plotChoices);

        var cropChoices = new List<OptionalChoice> { new(null, "(General / None)") };
        cropChoices.AddRange(_crops.Select(c => new OptionalChoice(c.CropId, c.DisplayLabel)));
        BindChoiceCombo(_cboExpCrop, cropChoices.ToList());
        BindChoiceCombo(_cboMoveCrop, cropChoices.ToList());

        var harvestChoices = new List<OptionalChoice> { new(null, "(None)") };
        harvestChoices.AddRange(_harvests.Select(h => new OptionalChoice(h.HarvestId, h.ToString())));
        BindChoiceCombo(_cboMoveHarvest, harvestChoices);

        string prevFacilityFilter = _cboFilterFacility.SelectedItem?.ToString() ?? "All Facilities";
        var facilityFilters = new List<string> { "All Facilities" };
        facilityFilters.AddRange(BananaSeedData.PackingFacilities
            .Concat(_movements.Select(m => m.PackingFacility))
            .Where(f => !string.IsNullOrWhiteSpace(f))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(f => f));
        _cboFilterFacility.DataSource = facilityFilters;
        if (facilityFilters.Contains(prevFacilityFilter))
        {
            _cboFilterFacility.SelectedItem = prevFacilityFilter;
        }

        _gridExpenses.DataSource = _expenses.Select(e => new
        {
            e.ExpenseId,
            Date = e.ExpenseDate.ToString("yyyy-MM-dd"),
            e.Category,
            Plot = string.IsNullOrEmpty(e.PlotName) ? "-" : e.PlotName,
            Crop = string.IsNullOrEmpty(e.CropName) ? "-" : e.CropName,
            e.Description,
            Amount = e.Amount.ToString("N2")
        }).ToList();

        BindMovementGrid();

        decimal totalStockIn = _movements.Where(SummaryCalculator.IsStockIn).Sum(SummaryCalculator.ComputeMovementTotal);
        decimal totalStockOut = _movements.Where(SummaryCalculator.IsStockOut).Sum(SummaryCalculator.ComputeMovementTotal);
        decimal totalExp = _expenses.Sum(e => e.Amount);
        decimal net = totalStockOut - totalExp;

        _lblFinanceBanner.Text =
            $"Phase 3 Summary   |   Stock In: PHP {totalStockIn:N2}   |   Stock Out (Sales): PHP {totalStockOut:N2}   |   Expenses: PHP {totalExp:N2}   |   Net Profit: PHP {net:N2}";
        _lblFinanceBanner.ForeColor = net >= 0m ? UiHelpers.HeaderGreen : UiHelpers.DangerRed;
    }

    private void BindMovementGrid()
    {
        string typeFilter = _cboFilterType.SelectedItem?.ToString() ?? "All";
        string facFilter = _cboFilterFacility.SelectedItem?.ToString() ?? "All Facilities";

        var filtered = _movements.Where(m =>
            (typeFilter == "All" || string.Equals(m.MovementType, typeFilter, StringComparison.OrdinalIgnoreCase)) &&
            (facFilter == "All Facilities" || string.Equals(m.PackingFacility, facFilter, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        _gridMovements.DataSource = filtered.Select(m => new
        {
            m.MovementId,
            Date = m.MovementDate.ToString("yyyy-MM-dd"),
            Type = m.MovementType,
            Facility = m.PackingFacility,
            Category = m.ItemCategory,
            Item = m.ItemName,
            Party = m.PartyName,
            Qty = m.Quantity.ToString("N2"),
            m.Unit,
            UnitPrice = m.UnitPrice.ToString("N2"),
            TotalPHP = SummaryCalculator.ComputeMovementTotal(m).ToString("N2"),
            m.Notes
        }).ToList();

        decimal inSum = filtered.Where(SummaryCalculator.IsStockIn).Sum(SummaryCalculator.ComputeMovementTotal);
        decimal outSum = filtered.Where(SummaryCalculator.IsStockOut).Sum(SummaryCalculator.ComputeMovementTotal);
        _lblMoveSummary.Text = $"Entries: {filtered.Count}  |  In: PHP {inSum:N2}  |  Out: PHP {outSum:N2}";
    }

    private void GridMovements_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var row = _gridMovements.Rows[e.RowIndex];
        string? type = row.Cells["Type"]?.Value?.ToString();
        if (string.Equals(type, "Stock In", StringComparison.OrdinalIgnoreCase))
        {
            row.DefaultCellStyle.BackColor = Color.FromArgb(236, 248, 240);
        }
        else if (string.Equals(type, "Stock Out", StringComparison.OrdinalIgnoreCase))
        {
            row.DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 236);
        }
    }

    private static void BindChoiceCombo(ComboBox combo, List<OptionalChoice> items)
    {
        combo.DataSource = null;
        combo.DataSource = items;
        combo.DisplayMember = nameof(OptionalChoice.Label);
        combo.ValueMember = nameof(OptionalChoice.Id);
    }

    private static void SelectOptionalId(ComboBox combo, int? id)
    {
        if (combo.DataSource is not IEnumerable<OptionalChoice> list) return;
        var match = list.FirstOrDefault(x => x.Id == id);
        if (match != null) combo.SelectedItem = match;
    }

    private void LoadSelectedExpense()
    {
        if (_gridExpenses.CurrentRow == null || _gridExpenses.CurrentRow.Cells["ExpenseId"]?.Value is not int id)
        {
            return;
        }

        var exp = _expenses.FirstOrDefault(e => e.ExpenseId == id);
        if (exp == null) return;

        _selectedExpenseId = exp.ExpenseId;
        _dtpExpDate.Value = exp.ExpenseDate;
        _cboExpCategory.Text = exp.Category;
        SelectOptionalId(_cboExpPlot, exp.PlotId);
        SelectOptionalId(_cboExpCrop, exp.CropId);
        _txtExpDesc.Text = exp.Description;
        _numExpAmount.Value = Math.Clamp(exp.Amount, _numExpAmount.Minimum, _numExpAmount.Maximum);
    }

    private void LoadSelectedMovement()
    {
        if (_gridMovements.CurrentRow == null || _gridMovements.CurrentRow.Cells["MovementId"]?.Value is not int id)
        {
            return;
        }

        var m = _movements.FirstOrDefault(x => x.MovementId == id);
        if (m == null) return;

        _selectedMovementId = m.MovementId;
        _dtpMoveDate.Value = m.MovementDate;
        _cboMoveType.SelectedItem = m.MovementType;
        _cboFacility.Text = m.PackingFacility;
        _cboItemCategory.Text = m.ItemCategory;
        _txtItemName.Text = m.ItemName;
        _txtParty.Text = m.PartyName;
        SelectOptionalId(_cboMoveCrop, m.CropId);
        SelectOptionalId(_cboMoveHarvest, m.HarvestId);
        _numMoveQty.Value = Math.Clamp(m.Quantity, _numMoveQty.Minimum, _numMoveQty.Maximum);
        _cboMoveUnit.Text = m.Unit;
        _numUnitPrice.Value = Math.Clamp(m.UnitPrice, _numUnitPrice.Minimum, _numUnitPrice.Maximum);
        _txtMoveNotes.Text = m.Notes;
        UpdateComputedTotal();
    }

    private void SaveExpense(bool isNew)
    {
        if (string.IsNullOrWhiteSpace(_cboExpCategory.Text))
        {
            UiHelpers.ShowWarning(this, "Expense Category is required.");
            return;
        }

        if (_numExpAmount.Value <= 0)
        {
            UiHelpers.ShowWarning(this, "Expense Amount must be greater than 0.");
            return;
        }

        if (!isNew && !_selectedExpenseId.HasValue)
        {
            UiHelpers.ShowWarning(this, "Select an expense row first.");
            return;
        }

        var expense = new Expense
        {
            ExpenseId = _selectedExpenseId ?? 0,
            ExpenseDate = _dtpExpDate.Value.Date,
            Category = _cboExpCategory.Text,
            PlotId = (_cboExpPlot.SelectedItem as OptionalChoice)?.Id,
            CropId = (_cboExpCrop.SelectedItem as OptionalChoice)?.Id,
            Description = _txtExpDesc.Text,
            Amount = _numExpAmount.Value
        };

        try
        {
            if (isNew) _repo.AddExpense(expense);
            else _repo.UpdateExpense(expense);
            ClearExpenseForm();
            _onDataChanged();
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(this, "Expense Error", ex);
        }
    }

    private void DeleteExpense()
    {
        if (!_selectedExpenseId.HasValue)
        {
            UiHelpers.ShowWarning(this, "Select an expense to delete.");
            return;
        }

        if (!UiHelpers.ConfirmDelete(this, $"expense #{_selectedExpenseId.Value}")) return;

        try
        {
            _repo.DeleteExpense(_selectedExpenseId.Value);
            ClearExpenseForm();
            _onDataChanged();
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(this, "Delete Expense Error", ex);
        }
    }

    private void SaveMovement(bool isNew)
    {
        if (string.IsNullOrWhiteSpace(_txtItemName.Text))
        {
            UiHelpers.ShowWarning(this, "Item Name is required.");
            return;
        }

        if (string.IsNullOrWhiteSpace(_cboFacility.Text))
        {
            UiHelpers.ShowWarning(this, "Packing Facility / Area is required.");
            return;
        }

        if (_numMoveQty.Value <= 0)
        {
            UiHelpers.ShowWarning(this, "Quantity must be greater than 0.");
            return;
        }

        if (!isNew && !_selectedMovementId.HasValue)
        {
            UiHelpers.ShowWarning(this, "Select a stock movement row first.");
            return;
        }

        var movement = new StockMovement
        {
            MovementId = _selectedMovementId ?? 0,
            MovementDate = _dtpMoveDate.Value.Date,
            MovementType = _cboMoveType.SelectedItem?.ToString() ?? "Stock Out",
            PackingFacility = _cboFacility.Text,
            ItemCategory = _cboItemCategory.Text,
            ItemName = _txtItemName.Text,
            PartyName = _txtParty.Text,
            CropId = (_cboMoveCrop.SelectedItem as OptionalChoice)?.Id,
            HarvestId = (_cboMoveHarvest.SelectedItem as OptionalChoice)?.Id,
            Quantity = _numMoveQty.Value,
            Unit = string.IsNullOrWhiteSpace(_cboMoveUnit.Text) ? "boxes" : _cboMoveUnit.Text,
            UnitPrice = _numUnitPrice.Value,
            Notes = _txtMoveNotes.Text
        };

        try
        {
            if (isNew) _repo.AddStockMovement(movement);
            else _repo.UpdateStockMovement(movement);
            ClearMovementForm();
            _onDataChanged();
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(this, "Stock Movement Error", ex);
        }
    }

    private void DeleteMovement()
    {
        if (!_selectedMovementId.HasValue)
        {
            UiHelpers.ShowWarning(this, "Select a stock movement to delete.");
            return;
        }

        if (!UiHelpers.ConfirmDelete(this, $"stock movement #{_selectedMovementId.Value}")) return;

        try
        {
            _repo.DeleteStockMovement(_selectedMovementId.Value);
            ClearMovementForm();
            _onDataChanged();
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(this, "Delete Stock Movement Error", ex);
        }
    }

    private void ClearExpenseForm()
    {
        _selectedExpenseId = null;
        _dtpExpDate.Value = DateTime.Today;
        _cboExpCategory.SelectedIndex = 0;
        if (_cboExpPlot.Items.Count > 0) _cboExpPlot.SelectedIndex = 0;
        if (_cboExpCrop.Items.Count > 0) _cboExpCrop.SelectedIndex = 0;
        _txtExpDesc.Clear();
        _numExpAmount.Value = 0;
    }

    private void ClearMovementForm()
    {
        _selectedMovementId = null;
        _dtpMoveDate.Value = DateTime.Today;
        _cboMoveType.SelectedIndex = 1;
        _cboFacility.SelectedIndex = 0;
        _cboItemCategory.SelectedIndex = 0;
        _txtItemName.Clear();
        _txtParty.Clear();
        if (_cboMoveCrop.Items.Count > 0) _cboMoveCrop.SelectedIndex = 0;
        if (_cboMoveHarvest.Items.Count > 0) _cboMoveHarvest.SelectedIndex = 0;
        _numMoveQty.Value = 0;
        _cboMoveUnit.SelectedIndex = 0;
        _numUnitPrice.Value = 0;
        _txtMoveNotes.Clear();
        UpdateComputedTotal();
    }

    private sealed record OptionalChoice(int? Id, string Label);
}
