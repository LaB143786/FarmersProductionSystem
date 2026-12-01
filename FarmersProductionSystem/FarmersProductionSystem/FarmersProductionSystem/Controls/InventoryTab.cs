using FarmersProductionSystem.Data;
using FarmersProductionSystem.Forms;
using FarmersProductionSystem.Models;

namespace FarmersProductionSystem.Controls;

/// <summary>
/// Phase 3: Farm Inventory & Supplies CRUD with stock-in/stock-out and low-stock highlighting.
/// </summary>
public sealed class InventoryTab : UserControl
{
    private readonly FarmRepository _repo;
    private readonly Action _onDataChanged;

    private List<InventoryItem> _items = new();
    private int? _selectedItemId;

    private readonly TextBox _txtName = new() { Width = 200 };
    private readonly ComboBox _cboCategory = new() { DropDownStyle = ComboBoxStyle.DropDown, Width = 170 };
    private readonly NumericUpDown _numQuantity = new() { DecimalPlaces = 2, Maximum = 1000000, Width = 130 };
    private readonly ComboBox _cboUnit = new() { DropDownStyle = ComboBoxStyle.DropDown, Width = 120 };
    private readonly NumericUpDown _numReorder = new() { DecimalPlaces = 2, Maximum = 1000000, Value = 10, Width = 130 };
    private readonly TextBox _txtNotes = new() { Width = 200, Multiline = true, Height = 54 };

    private readonly NumericUpDown _numAdjustAmount = new() { DecimalPlaces = 2, Maximum = 100000, Value = 1, Width = 95 };
    private readonly CheckBox _chkLowStockOnly = new() { Text = "Show Low-Stock Only", AutoSize = true };
    private readonly Label _lblStockSummary = new() { AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = UiHelpers.HeaderGreen };
    private readonly DataGridView _gridInventory = new() { Dock = DockStyle.Fill };

    public InventoryTab(FarmRepository repo, Action onDataChanged)
    {
        _repo = repo;
        _onDataChanged = onDataChanged;
        BackColor = UiHelpers.CanvasLight;
        Padding = new Padding(12);

        _cboCategory.Items.AddRange(new object[] { "Seeds", "Fertilizer", "Pesticide", "Feed", "Tools & Equipment", "Fuel", "Packaging" });
        _cboCategory.SelectedIndex = 0;

        _cboUnit.Items.AddRange(new object[] { "kg", "bags", "liters", "packs", "units", "sacks" });
        _cboUnit.SelectedIndex = 0;

        _chkLowStockOnly.CheckedChanged += (_, _) => BindGrid();

        var group = new GroupBox
        {
            Text = "Phase 3: Farm Supplies & Inventory",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = UiHelpers.HeaderGreen,
            Padding = new Padding(10)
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
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        AddRow(form, 0, "Item Name *:", _txtName);
        AddRow(form, 1, "Category *:", _cboCategory);
        AddRow(form, 2, "Quantity:", _numQuantity);
        AddRow(form, 3, "Unit:", _cboUnit);
        AddRow(form, 4, "Reorder Level:", _numReorder);
        AddRow(form, 5, "Notes:", _txtNotes);

        var btnBar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Margin = new Padding(0, 8, 0, 0) };
        var btnAdd = UiHelpers.CreateButton("Add Item", UiHelpers.PrimaryGreen, 90);
        var btnUpdate = UiHelpers.CreateButton("Update", UiHelpers.SecondarySlate, 75);
        var btnDelete = UiHelpers.CreateButton("Delete", UiHelpers.DangerRed, 70);
        var btnClear = UiHelpers.CreateButton("Clear", Color.Gray, 60);

        btnAdd.Click += (_, _) => SaveItem(isNew: true);
        btnUpdate.Click += (_, _) => SaveItem(isNew: false);
        btnDelete.Click += (_, _) => DeleteItem();
        btnClear.Click += (_, _) => ClearForm();

        btnBar.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });
        form.Controls.Add(btnBar, 0, 6);
        form.SetColumnSpan(btnBar, 2);

        var adjustBox = new GroupBox
        {
            Text = "Quick Stock Adjustment (Selected Item)",
            Dock = DockStyle.Top,
            Height = 74,
            Font = new Font("Segoe UI", 8.75F, FontStyle.Bold),
            Padding = new Padding(8)
        };
        var adjustFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };
        var btnStockIn = UiHelpers.CreateButton("+ Stock In", UiHelpers.PrimaryGreen, 95);
        var btnStockOut = UiHelpers.CreateButton("- Stock Out", UiHelpers.AmberWarn, 95);
        btnStockIn.Click += (_, _) => AdjustSelectedStock(positive: true);
        btnStockOut.Click += (_, _) => AdjustSelectedStock(positive: false);

        adjustFlow.Controls.Add(new Label { Text = "Qty:", AutoSize = true, Margin = new Padding(0, 7, 4, 0) });
        adjustFlow.Controls.Add(_numAdjustAmount);
        adjustFlow.Controls.Add(btnStockIn);
        adjustFlow.Controls.Add(btnStockOut);
        adjustBox.Controls.Add(adjustFlow);

        form.Controls.Add(adjustBox, 0, 7);
        form.SetColumnSpan(adjustBox, 2);

        var rightPanel = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
        rightPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rightPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var topBar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Font = new Font("Segoe UI", 9F) };
        _chkLowStockOnly.Margin = new Padding(0, 6, 14, 0);
        _lblStockSummary.Margin = new Padding(4, 6, 0, 0);
        topBar.Controls.Add(_chkLowStockOnly);
        topBar.Controls.Add(_lblStockSummary);

        UiHelpers.StyleGrid(_gridInventory);
        _gridInventory.SelectionChanged += (_, _) => LoadSelectedItem();
        _gridInventory.CellFormatting += GridInventory_CellFormatting;

        rightPanel.Controls.Add(topBar, 0, 0);
        rightPanel.Controls.Add(_gridInventory, 0, 1);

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

    public void BindData(List<InventoryItem> items)
    {
        _items = items;
        BindGrid();
    }

    private void BindGrid()
    {
        var filtered = _items
            .Where(i => !_chkLowStockOnly.Checked || i.IsLowStock)
            .ToList();

        _gridInventory.DataSource = filtered.Select(i => new
        {
            i.ItemId,
            Item = i.ItemName,
            i.Category,
            Quantity = i.Quantity.ToString("N2"),
            i.Unit,
            ReorderAt = i.ReorderLevel.ToString("N2"),
            StockState = i.IsLowStock ? "LOW STOCK" : "OK",
            Updated = i.LastUpdated.ToString("yyyy-MM-dd HH:mm"),
            i.Notes
        }).ToList();

        int lowCount = _items.Count(i => i.IsLowStock);
        _lblStockSummary.Text = $"Total Items: {_items.Count}   |   Low-Stock Alerts: {lowCount}";
        _lblStockSummary.ForeColor = lowCount > 0 ? UiHelpers.DangerRed : UiHelpers.HeaderGreen;
    }

    private void GridInventory_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var row = _gridInventory.Rows[e.RowIndex];
        if (row.Cells["StockState"]?.Value?.ToString() == "LOW STOCK")
        {
            row.DefaultCellStyle.BackColor = Color.FromArgb(254, 235, 235);
            row.DefaultCellStyle.ForeColor = UiHelpers.DangerRed;
        }
    }

    private void LoadSelectedItem()
    {
        if (_gridInventory.CurrentRow == null || _gridInventory.CurrentRow.Cells["ItemId"]?.Value is not int id)
        {
            return;
        }

        var item = _items.FirstOrDefault(i => i.ItemId == id);
        if (item == null) return;

        _selectedItemId = item.ItemId;
        _txtName.Text = item.ItemName;
        _cboCategory.Text = item.Category;
        _numQuantity.Value = Math.Clamp(item.Quantity, _numQuantity.Minimum, _numQuantity.Maximum);
        _cboUnit.Text = item.Unit;
        _numReorder.Value = Math.Clamp(item.ReorderLevel, _numReorder.Minimum, _numReorder.Maximum);
        _txtNotes.Text = item.Notes;
    }

    private void SaveItem(bool isNew)
    {
        if (string.IsNullOrWhiteSpace(_txtName.Text))
        {
            UiHelpers.ShowWarning(this, "Item Name is required.");
            return;
        }

        if (!isNew && !_selectedItemId.HasValue)
        {
            UiHelpers.ShowWarning(this, "Select an inventory item from the table first.");
            return;
        }

        var item = new InventoryItem
        {
            ItemId = _selectedItemId ?? 0,
            ItemName = _txtName.Text,
            Category = string.IsNullOrWhiteSpace(_cboCategory.Text) ? "General" : _cboCategory.Text,
            Quantity = _numQuantity.Value,
            Unit = string.IsNullOrWhiteSpace(_cboUnit.Text) ? "units" : _cboUnit.Text,
            ReorderLevel = _numReorder.Value,
            Notes = _txtNotes.Text
        };

        try
        {
            if (isNew) _repo.AddInventoryItem(item);
            else _repo.UpdateInventoryItem(item);
            ClearForm();
            _onDataChanged();
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(this, "Inventory Error", ex);
        }
    }

    private void AdjustSelectedStock(bool positive)
    {
        if (!_selectedItemId.HasValue)
        {
            UiHelpers.ShowWarning(this, "Select an inventory item from the table first.");
            return;
        }

        decimal delta = positive ? _numAdjustAmount.Value : -_numAdjustAmount.Value;
        try
        {
            _repo.AdjustInventoryQuantity(_selectedItemId.Value, delta);
            _onDataChanged();
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(this, "Stock Adjustment Error", ex);
        }
    }

    private void DeleteItem()
    {
        if (!_selectedItemId.HasValue)
        {
            UiHelpers.ShowWarning(this, "Select an inventory item to delete.");
            return;
        }

        if (!UiHelpers.ConfirmDelete(this, $"item '{_txtName.Text}'")) return;

        try
        {
            _repo.DeleteInventoryItem(_selectedItemId.Value);
            ClearForm();
            _onDataChanged();
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(this, "Delete Item Error", ex);
        }
    }

    private void ClearForm()
    {
        _selectedItemId = null;
        _txtName.Clear();
        _cboCategory.SelectedIndex = 0;
        _numQuantity.Value = 0;
        _cboUnit.SelectedIndex = 0;
        _numReorder.Value = 10;
        _txtNotes.Clear();
    }
}
