using FarmersProductionSystem.Data;
using FarmersProductionSystem.Forms;
using FarmersProductionSystem.Models;
using FarmersProductionSystem.Services;

namespace FarmersProductionSystem.Controls;

/// <summary>
/// Phase 2: Farm Expenses and Sales management with live profit summary.
/// </summary>
public sealed class ExpensesSalesTab : UserControl
{
    private readonly FarmRepository _repo;
    private readonly Action _onDataChanged;

    private List<Plot> _plots = new();
    private List<Crop> _crops = new();
    private List<HarvestLog> _harvests = new();
    private List<Expense> _expenses = new();
    private List<Sale> _sales = new();

    private int? _selectedExpenseId;
    private int? _selectedSaleId;

    private readonly Label _lblFinanceBanner = new()
    {
        Dock = DockStyle.Top,
        Height = 34,
        Font = new Font("Segoe UI", 9.75F, FontStyle.Bold),
        ForeColor = UiHelpers.HeaderGreen,
        BackColor = Color.FromArgb(233, 242, 237),
        TextAlign = ContentAlignment.MiddleLeft,
        Padding = new Padding(12, 0, 0, 0)
    };

    // Expense inputs
    private readonly DateTimePicker _dtpExpDate = new() { Format = DateTimePickerFormat.Short, Width = 120 };
    private readonly ComboBox _cboExpCategory = new() { DropDownStyle = ComboBoxStyle.DropDown, Width = 170 };
    private readonly ComboBox _cboExpPlot = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 190 };
    private readonly ComboBox _cboExpCrop = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 190 };
    private readonly TextBox _txtExpDesc = new() { Width = 190 };
    private readonly NumericUpDown _numExpAmount = new() { DecimalPlaces = 2, Maximum = 100000000, Width = 140 };
    private readonly DataGridView _gridExpenses = new() { Dock = DockStyle.Fill };

    // Sale inputs
    private readonly DateTimePicker _dtpSaleDate = new() { Format = DateTimePickerFormat.Short, Width = 120 };
    private readonly ComboBox _cboSaleCrop = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 190 };
    private readonly ComboBox _cboSaleHarvest = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 190 };
    private readonly TextBox _txtBuyer = new() { Width = 190 };
    private readonly NumericUpDown _numSaleQty = new() { DecimalPlaces = 2, Maximum = 10000000, Width = 130 };
    private readonly NumericUpDown _numSalePrice = new() { DecimalPlaces = 2, Maximum = 1000000, Width = 130 };
    private readonly Label _lblComputedSaleTotal = new() { AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = UiHelpers.PrimaryGreen };
    private readonly TextBox _txtSaleNotes = new() { Width = 190 };
    private readonly DataGridView _gridSales = new() { Dock = DockStyle.Fill };

    public ExpensesSalesTab(FarmRepository repo, Action onDataChanged)
    {
        _repo = repo;
        _onDataChanged = onDataChanged;
        BackColor = UiHelpers.CanvasLight;
        Padding = new Padding(10);

        _cboExpCategory.Items.AddRange(new object[]
        {
            "Seeds", "Fertilizer", "Pesticide", "Labor", "Irrigation", "Fuel & Equipment", "Transport", "Other"
        });
        _cboExpCategory.SelectedIndex = 0;

        _numSaleQty.ValueChanged += (_, _) => UpdateComputedSaleTotal();
        _numSalePrice.ValueChanged += (_, _) => UpdateComputedSaleTotal();
        UpdateComputedSaleTotal();

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 285
        };

        split.Panel1.Controls.Add(BuildExpensesSection());
        split.Panel2.Controls.Add(BuildSalesSection());

        Controls.Add(split);
        Controls.Add(_lblFinanceBanner);
    }

    private Control BuildExpensesSection()
    {
        var group = new GroupBox
        {
            Text = "Phase 2A: Farm Expenses",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = UiHelpers.HeaderGreen,
            Padding = new Padding(8)
        };

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 345F));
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

    private Control BuildSalesSection()
    {
        var group = new GroupBox
        {
            Text = "Phase 2B: Farm Sales",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = UiHelpers.HeaderGreen,
            Padding = new Padding(8)
        };

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 345F));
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

        AddRow(form, 0, "Sale Date:", _dtpSaleDate);
        AddRow(form, 1, "Crop (opt):", _cboSaleCrop);
        AddRow(form, 2, "Harvest (opt):", _cboSaleHarvest);
        AddRow(form, 3, "Buyer Name:", _txtBuyer);
        AddRow(form, 4, "Qty (kg) *:", _numSaleQty);
        AddRow(form, 5, "Price / kg *:", _numSalePrice);
        AddRow(form, 6, "Computed Total:", _lblComputedSaleTotal);
        AddRow(form, 7, "Notes:", _txtSaleNotes);

        var btnBar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Margin = new Padding(0, 6, 0, 0) };
        var btnAdd = UiHelpers.CreateButton("Add Sale", UiHelpers.PrimaryGreen, 100);
        var btnUpdate = UiHelpers.CreateButton("Update", UiHelpers.SecondarySlate, 75);
        var btnDelete = UiHelpers.CreateButton("Delete", UiHelpers.DangerRed, 70);
        var btnClear = UiHelpers.CreateButton("Clear", Color.Gray, 60);

        btnAdd.Click += (_, _) => SaveSale(isNew: true);
        btnUpdate.Click += (_, _) => SaveSale(isNew: false);
        btnDelete.Click += (_, _) => DeleteSale();
        btnClear.Click += (_, _) => ClearSaleForm();

        btnBar.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });
        form.Controls.Add(btnBar, 0, 8);
        form.SetColumnSpan(btnBar, 2);

        UiHelpers.StyleGrid(_gridSales);
        _gridSales.SelectionChanged += (_, _) => LoadSelectedSale();

        layout.Controls.Add(form, 0, 0);
        layout.Controls.Add(_gridSales, 1, 0);
        group.Controls.Add(layout);
        return group;
    }

    private static void AddRow(TableLayoutPanel panel, int row, string label, Control input)
    {
        panel.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(2, 6, 4, 2) }, 0, row);
        panel.Controls.Add(input, 1, row);
    }

    private void UpdateComputedSaleTotal()
    {
        decimal total = Math.Round(_numSaleQty.Value * _numSalePrice.Value, 2);
        _lblComputedSaleTotal.Text = $"PHP {total:N2}";
    }

    public void BindData(
        List<Plot> plots,
        List<Crop> crops,
        List<HarvestLog> harvests,
        List<Expense> expenses,
        List<Sale> sales)
    {
        _plots = plots;
        _crops = crops;
        _harvests = harvests;
        _expenses = expenses;
        _sales = sales;

        var plotChoices = new List<OptionalChoice> { new(null, "(General / None)") };
        plotChoices.AddRange(_plots.Select(p => new OptionalChoice(p.PlotId, p.PlotName)));
        BindChoiceCombo(_cboExpPlot, plotChoices);

        var cropChoices = new List<OptionalChoice> { new(null, "(General / None)") };
        cropChoices.AddRange(_crops.Select(c => new OptionalChoice(c.CropId, c.DisplayLabel)));
        BindChoiceCombo(_cboExpCrop, cropChoices.ToList());
        BindChoiceCombo(_cboSaleCrop, cropChoices.ToList());

        var harvestChoices = new List<OptionalChoice> { new(null, "(None)") };
        harvestChoices.AddRange(_harvests.Select(h => new OptionalChoice(h.HarvestId, h.ToString())));
        BindChoiceCombo(_cboSaleHarvest, harvestChoices);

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

        _gridSales.DataSource = _sales.Select(s => new
        {
            s.SaleId,
            Date = s.SaleDate.ToString("yyyy-MM-dd"),
            Crop = string.IsNullOrEmpty(s.CropName) ? "-" : s.CropName,
            Buyer = s.BuyerName,
            QtyKg = s.QuantityKg.ToString("N2"),
            PricePerKg = s.PricePerKg.ToString("N2"),
            Total = SummaryCalculator.ComputeSaleTotal(s).ToString("N2"),
            s.Notes
        }).ToList();

        decimal totalSales = _sales.Sum(SummaryCalculator.ComputeSaleTotal);
        decimal totalExp = _expenses.Sum(e => e.Amount);
        decimal net = totalSales - totalExp;
        _lblFinanceBanner.Text =
            $"Phase 2 Summary   |   Total Sales: PHP {totalSales:N2}   |   Total Expenses: PHP {totalExp:N2}   |   Net Profit: PHP {net:N2}";
        _lblFinanceBanner.ForeColor = net >= 0m ? UiHelpers.HeaderGreen : UiHelpers.DangerRed;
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

    private void LoadSelectedSale()
    {
        if (_gridSales.CurrentRow == null || _gridSales.CurrentRow.Cells["SaleId"]?.Value is not int id)
        {
            return;
        }

        var sale = _sales.FirstOrDefault(s => s.SaleId == id);
        if (sale == null) return;

        _selectedSaleId = sale.SaleId;
        _dtpSaleDate.Value = sale.SaleDate;
        SelectOptionalId(_cboSaleCrop, sale.CropId);
        SelectOptionalId(_cboSaleHarvest, sale.HarvestId);
        _txtBuyer.Text = sale.BuyerName;
        _numSaleQty.Value = Math.Clamp(sale.QuantityKg, _numSaleQty.Minimum, _numSaleQty.Maximum);
        _numSalePrice.Value = Math.Clamp(sale.PricePerKg, _numSalePrice.Minimum, _numSalePrice.Maximum);
        _txtSaleNotes.Text = sale.Notes;
        UpdateComputedSaleTotal();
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

    private void SaveSale(bool isNew)
    {
        if (_numSaleQty.Value <= 0 || _numSalePrice.Value <= 0)
        {
            UiHelpers.ShowWarning(this, "Quantity (kg) and Price/kg must be greater than 0.");
            return;
        }

        if (!isNew && !_selectedSaleId.HasValue)
        {
            UiHelpers.ShowWarning(this, "Select a sale row first.");
            return;
        }

        var sale = new Sale
        {
            SaleId = _selectedSaleId ?? 0,
            SaleDate = _dtpSaleDate.Value.Date,
            CropId = (_cboSaleCrop.SelectedItem as OptionalChoice)?.Id,
            HarvestId = (_cboSaleHarvest.SelectedItem as OptionalChoice)?.Id,
            BuyerName = _txtBuyer.Text,
            QuantityKg = _numSaleQty.Value,
            PricePerKg = _numSalePrice.Value,
            Notes = _txtSaleNotes.Text
        };

        try
        {
            if (isNew) _repo.AddSale(sale);
            else _repo.UpdateSale(sale);
            ClearSaleForm();
            _onDataChanged();
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(this, "Sale Error", ex);
        }
    }

    private void DeleteSale()
    {
        if (!_selectedSaleId.HasValue)
        {
            UiHelpers.ShowWarning(this, "Select a sale to delete.");
            return;
        }

        if (!UiHelpers.ConfirmDelete(this, $"sale #{_selectedSaleId.Value}")) return;

        try
        {
            _repo.DeleteSale(_selectedSaleId.Value);
            ClearSaleForm();
            _onDataChanged();
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(this, "Delete Sale Error", ex);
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

    private void ClearSaleForm()
    {
        _selectedSaleId = null;
        _dtpSaleDate.Value = DateTime.Today;
        if (_cboSaleCrop.Items.Count > 0) _cboSaleCrop.SelectedIndex = 0;
        if (_cboSaleHarvest.Items.Count > 0) _cboSaleHarvest.SelectedIndex = 0;
        _txtBuyer.Clear();
        _numSaleQty.Value = 0;
        _numSalePrice.Value = 0;
        _txtSaleNotes.Clear();
        UpdateComputedSaleTotal();
    }

    private sealed record OptionalChoice(int? Id, string Label);
}
