using FarmersProductionSystem.Data;
using FarmersProductionSystem.Forms;
using FarmersProductionSystem.Models;

namespace FarmersProductionSystem.Controls;

/// <summary>
/// Phase 4: Farm Inventory (with Total Estimated Sales) and Bill of Materials (BoM)
/// covering Packaging Boxes, EPE Foam, Polyethylene (PE) Liner Bag, and Banana.
/// </summary>
public sealed class InventoryBomTab : UserControl
{
    private readonly FarmRepository _repo;
    private readonly Action _onDataChanged;

    private List<InventoryItem> _items = new();
    private List<BomItem> _bomItems = new();
    private int? _selectedItemId;
    private int? _selectedBomId;

    // Inventory inputs (Phase 4A)
    private readonly TextBox _txtName = new() { Width = 195 };
    private readonly ComboBox _cboCategory = new() { DropDownStyle = ComboBoxStyle.DropDown, Width = 195 };
    private readonly ComboBox _cboInvFacility = new() { DropDownStyle = ComboBoxStyle.DropDown, Width = 195 };
    private readonly NumericUpDown _numQuantity = new() { DecimalPlaces = 2, Maximum = 1000000, Width = 105 };
    private readonly ComboBox _cboUnit = new() { DropDownStyle = ComboBoxStyle.DropDown, Width = 85 };
    private readonly NumericUpDown _numUnitPrice = new() { DecimalPlaces = 2, Maximum = 1000000, Width = 120 };
    private readonly Label _lblItemEstSales = new() { AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = UiHelpers.PrimaryGreen };
    private readonly NumericUpDown _numReorder = new() { DecimalPlaces = 2, Maximum = 1000000, Value = 10, Width = 120 };
    private readonly TextBox _txtNotes = new() { Width = 195 };

    private readonly NumericUpDown _numAdjustAmount = new() { DecimalPlaces = 2, Maximum = 100000, Value = 1, Width = 85 };
    private readonly CheckBox _chkLowStockOnly = new() { Text = "Low-Stock Only", AutoSize = true };
    private readonly Label _lblStockSummary = new() { AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = UiHelpers.HeaderGreen };
    private readonly DataGridView _gridInventory = new() { Dock = DockStyle.Fill };

    // BoM inputs (Phase 4B)
    private readonly ComboBox _cboPackProduct = new() { DropDownStyle = ComboBoxStyle.DropDown, Width = 200 };
    private readonly ComboBox _cboBomComponent = new() { DropDownStyle = ComboBoxStyle.DropDown, Width = 200 };
    private readonly ComboBox _cboBomInventory = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
    private readonly ComboBox _cboBomFacility = new() { DropDownStyle = ComboBoxStyle.DropDown, Width = 200 };
    private readonly NumericUpDown _numQtyPerBox = new() { DecimalPlaces = 2, Maximum = 100000, Value = 1, Width = 105 };
    private readonly ComboBox _cboBomUnit = new() { DropDownStyle = ComboBoxStyle.DropDown, Width = 85 };
    private readonly NumericUpDown _numBomUnitCost = new() { DecimalPlaces = 2, Maximum = 1000000, Width = 120 };
    private readonly TextBox _txtBomNotes = new() { Width = 200 };

    private readonly ComboBox _cboCalcProduct = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 195 };
    private readonly NumericUpDown _numTargetBoxes = new() { DecimalPlaces = 0, Minimum = 1, Maximum = 100000, Value = 20, Width = 70 };
    private readonly NumericUpDown _numBoxSellPrice = new() { DecimalPlaces = 2, Minimum = 0, Maximum = 100000, Value = 680, Width = 80 };
    private readonly Label _lblBomCalcStatus = new() { AutoSize = true, Font = new Font("Segoe UI", 8.75F, FontStyle.Bold), ForeColor = UiHelpers.HeaderGreen };
    private readonly DataGridView _gridBom = new() { Dock = DockStyle.Fill };

    public InventoryBomTab(FarmRepository repo, Action onDataChanged)
    {
        _repo = repo;
        _onDataChanged = onDataChanged;
        BackColor = UiHelpers.CanvasLight;
        Padding = new Padding(10);

        _cboCategory.Items.AddRange(BananaSeedData.InventoryCategories.Cast<object>().ToArray());
        _cboCategory.SelectedIndex = 0;

        _cboInvFacility.Items.AddRange(BananaSeedData.PackingFacilities.Cast<object>().ToArray());
        _cboInvFacility.SelectedIndex = 0;

        _cboUnit.Items.AddRange(new object[] { "pcs", "boxes", "kg", "bags", "liters", "rolls" });
        _cboUnit.SelectedIndex = 0;

        _cboPackProduct.Items.AddRange(new object[]
        {
            "Cavendish Export Box (13.5 kg)",
            "Lakatan Domestic Box (15 kg)"
        });
        _cboPackProduct.SelectedIndex = 0;

        _cboBomComponent.Items.AddRange(BananaSeedData.BomComponentPresets.Cast<object>().ToArray());
        _cboBomComponent.SelectedIndex = 0;

        _cboBomFacility.Items.AddRange(BananaSeedData.PackingFacilities.Cast<object>().ToArray());
        _cboBomFacility.SelectedIndex = 0;

        _cboBomUnit.Items.AddRange(new object[] { "pcs", "kg", "sheets", "bags", "boxes" });
        _cboBomUnit.SelectedIndex = 0;

        _numQuantity.ValueChanged += (_, _) => UpdateItemEstimatedSales();
        _numUnitPrice.ValueChanged += (_, _) => UpdateItemEstimatedSales();
        _chkLowStockOnly.CheckedChanged += (_, _) => BindInventoryGrid();

        _cboCalcProduct.SelectedIndexChanged += (_, _) => UpdateBomCalculator();
        _numTargetBoxes.ValueChanged += (_, _) => UpdateBomCalculator();
        _numBoxSellPrice.ValueChanged += (_, _) => UpdateBomCalculator();

        UpdateItemEstimatedSales();

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 320
        };

        split.Panel1.Controls.Add(BuildInventorySection());
        split.Panel2.Controls.Add(BuildBomSection());
        Controls.Add(split);
    }

    private Control BuildInventorySection()
    {
        var group = new GroupBox
        {
            Text = "Phase 4A: Farm & Packing Inventory (with Total Estimated Sales)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = UiHelpers.HeaderGreen,
            Padding = new Padding(8)
        };

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 355F));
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
        qtyUnitFlow.Controls.Add(_numQuantity);
        qtyUnitFlow.Controls.Add(_cboUnit);

        AddRow(form, 0, "Item Name *:", _txtName);
        AddRow(form, 1, "Category *:", _cboCategory);
        AddRow(form, 2, "Packing Area *:", _cboInvFacility);
        AddRow(form, 3, "Qty & Unit:", qtyUnitFlow);
        AddRow(form, 4, "Est. Unit Price:", _numUnitPrice);
        AddRow(form, 5, "Item Est. Sales:", _lblItemEstSales);
        AddRow(form, 6, "Reorder Level:", _numReorder);
        AddRow(form, 7, "Notes:", _txtNotes);

        var btnBar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Margin = new Padding(0, 6, 0, 0) };
        var btnAdd = UiHelpers.CreateButton("Add Item", UiHelpers.PrimaryGreen, 85);
        var btnUpdate = UiHelpers.CreateButton("Update", UiHelpers.SecondarySlate, 75);
        var btnDelete = UiHelpers.CreateButton("Delete", UiHelpers.DangerRed, 70);
        var btnClear = UiHelpers.CreateButton("Clear", Color.Gray, 60);

        btnAdd.Click += (_, _) => SaveItem(isNew: true);
        btnUpdate.Click += (_, _) => SaveItem(isNew: false);
        btnDelete.Click += (_, _) => DeleteItem();
        btnClear.Click += (_, _) => ClearItemForm();

        btnBar.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });
        form.Controls.Add(btnBar, 0, 8);
        form.SetColumnSpan(btnBar, 2);

        var adjustBox = new GroupBox
        {
            Text = "Quick Stock In / Out (Selected Item)",
            Dock = DockStyle.Top,
            Height = 64,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            Padding = new Padding(6)
        };
        var adjustFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };
        var btnStockIn = UiHelpers.CreateButton("+ Stock In", UiHelpers.PrimaryGreen, 92);
        var btnStockOut = UiHelpers.CreateButton("- Stock Out", UiHelpers.AmberWarn, 92);
        btnStockIn.Click += (_, _) => AdjustSelectedStock(positive: true);
        btnStockOut.Click += (_, _) => AdjustSelectedStock(positive: false);

        adjustFlow.Controls.Add(new Label { Text = "Qty:", AutoSize = true, Margin = new Padding(0, 6, 4, 0) });
        adjustFlow.Controls.Add(_numAdjustAmount);
        adjustFlow.Controls.Add(btnStockIn);
        adjustFlow.Controls.Add(btnStockOut);
        adjustBox.Controls.Add(adjustFlow);

        form.Controls.Add(adjustBox, 0, 9);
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
        return group;
    }

    private Control BuildBomSection()
    {
        var group = new GroupBox
        {
            Text = "Phase 4B: Bill of Materials (BoM) — Packaging Boxes, EPE Foam, Polyethylene (PE) Liner Bag & Banana",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = UiHelpers.HeaderGreen,
            Padding = new Padding(8)
        };

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 355F));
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
        qtyUnitFlow.Controls.Add(_numQtyPerBox);
        qtyUnitFlow.Controls.Add(_cboBomUnit);

        AddRow(form, 0, "Pack Product *:", _cboPackProduct);
        AddRow(form, 1, "Component *:", _cboBomComponent);
        AddRow(form, 2, "Linked Stock:", _cboBomInventory);
        AddRow(form, 3, "Packing Area:", _cboBomFacility);
        AddRow(form, 4, "Qty / Box *:", qtyUnitFlow);
        AddRow(form, 5, "Unit Cost (PHP):", _numBomUnitCost);
        AddRow(form, 6, "Notes:", _txtBomNotes);

        var btnBar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Margin = new Padding(0, 6, 0, 0) };
        var btnAdd = UiHelpers.CreateButton("Add BoM", UiHelpers.PrimaryGreen, 85);
        var btnUpdate = UiHelpers.CreateButton("Update", UiHelpers.SecondarySlate, 75);
        var btnDelete = UiHelpers.CreateButton("Delete", UiHelpers.DangerRed, 70);
        var btnClear = UiHelpers.CreateButton("Clear", Color.Gray, 60);

        btnAdd.Click += (_, _) => SaveBom(isNew: true);
        btnUpdate.Click += (_, _) => SaveBom(isNew: false);
        btnDelete.Click += (_, _) => DeleteBom();
        btnClear.Click += (_, _) => ClearBomForm();

        btnBar.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });
        form.Controls.Add(btnBar, 0, 7);
        form.SetColumnSpan(btnBar, 2);

        var rightPanel = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3 };
        rightPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rightPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rightPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var calcBar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Font = new Font("Segoe UI", 9F) };
        var btnPack = UiHelpers.CreateButton("Pack Boxes (Deduct BoM)", UiHelpers.PrimaryGreen, 175);
        btnPack.Click += (_, _) => ExecutePackBoxes();

        calcBar.Controls.Add(new Label { Text = "Pack:", AutoSize = true, Margin = new Padding(0, 7, 4, 0) });
        calcBar.Controls.Add(_cboCalcProduct);
        calcBar.Controls.Add(new Label { Text = "Boxes:", AutoSize = true, Margin = new Padding(8, 7, 4, 0) });
        calcBar.Controls.Add(_numTargetBoxes);
        calcBar.Controls.Add(new Label { Text = "Sell/Box:", AutoSize = true, Margin = new Padding(8, 7, 4, 0) });
        calcBar.Controls.Add(_numBoxSellPrice);
        calcBar.Controls.Add(btnPack);

        _lblBomCalcStatus.Margin = new Padding(2, 4, 2, 6);

        UiHelpers.StyleGrid(_gridBom);
        _gridBom.SelectionChanged += (_, _) => LoadSelectedBom();

        rightPanel.Controls.Add(calcBar, 0, 0);
        rightPanel.Controls.Add(_lblBomCalcStatus, 0, 1);
        rightPanel.Controls.Add(_gridBom, 0, 2);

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

    private void UpdateItemEstimatedSales()
    {
        decimal est = Math.Round(_numQuantity.Value * _numUnitPrice.Value, 2);
        _lblItemEstSales.Text = $"PHP {est:N2}";
    }

    public void BindData(List<InventoryItem> items, List<BomItem> bomItems)
    {
        _items = items;
        _bomItems = bomItems;

        var invChoices = new List<OptionalChoice> { new(null, "(Not Linked)") };
        invChoices.AddRange(_items.Select(i => new OptionalChoice(i.ItemId, $"{i.ItemName} ({i.Quantity:N2} {i.Unit})")));
        _cboBomInventory.DataSource = invChoices;
        _cboBomInventory.DisplayMember = nameof(OptionalChoice.Label);
        _cboBomInventory.ValueMember = nameof(OptionalChoice.Id);

        string? prevCalcProduct = _cboCalcProduct.SelectedItem?.ToString();
        var packProducts = _bomItems
            .Select(b => b.PackProductName)
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(n => n)
            .ToList();
        _cboCalcProduct.DataSource = packProducts;
        if (prevCalcProduct != null && packProducts.Contains(prevCalcProduct))
        {
            _cboCalcProduct.SelectedItem = prevCalcProduct;
        }

        BindInventoryGrid();
        BindBomGrid();
        UpdateBomCalculator();
    }

    private void BindInventoryGrid()
    {
        var filtered = _items
            .Where(i => !_chkLowStockOnly.Checked || i.IsLowStock)
            .ToList();

        _gridInventory.DataSource = filtered.Select(i => new
        {
            i.ItemId,
            Item = i.ItemName,
            i.Category,
            Facility = i.PackingFacility,
            Qty = i.Quantity.ToString("N2"),
            i.Unit,
            UnitPrice = i.UnitPrice.ToString("N2"),
            EstSalesPHP = i.EstimatedSalesValue.ToString("N2"),
            ReorderAt = i.ReorderLevel.ToString("N2"),
            StockState = i.IsLowStock ? "LOW STOCK" : "OK",
            i.Notes
        }).ToList();

        int lowCount = _items.Count(i => i.IsLowStock);
        decimal totalEstSales = _items.Sum(i => i.EstimatedSalesValue);
        _lblStockSummary.Text =
            $"Items: {_items.Count}  |  Low-Stock: {lowCount}  |  Total Inventory Est. Sales: PHP {totalEstSales:N2}";
        _lblStockSummary.ForeColor = lowCount > 0 ? UiHelpers.DangerRed : UiHelpers.HeaderGreen;
    }

    private void BindBomGrid()
    {
        var invMap = _items.ToDictionary(i => i.ItemId);

        _gridBom.DataSource = _bomItems.Select(b =>
        {
            string available = b.InventoryItemId.HasValue && invMap.TryGetValue(b.InventoryItemId.Value, out var inv)
                ? $"{inv.Quantity:N2} {inv.Unit}"
                : "-";
            return new
            {
                b.BomId,
                PackProduct = b.PackProductName,
                Component = b.ComponentName,
                LinkedStock = string.IsNullOrEmpty(b.InventoryItemName) ? "-" : b.InventoryItemName,
                Facility = b.PackingFacility,
                QtyPerBox = b.QtyPerBox.ToString("N2"),
                b.Unit,
                UnitCost = b.UnitCost.ToString("N2"),
                LineCost = b.LineCostPerBox.ToString("N2"),
                OnHand = available,
                b.Notes
            };
        }).ToList();
    }

    private void UpdateBomCalculator()
    {
        string? product = _cboCalcProduct.SelectedItem?.ToString();
        if (string.IsNullOrWhiteSpace(product))
        {
            _lblBomCalcStatus.Text = "Add BoM lines (Packaging Boxes, EPE Foam, PE Liner Bag, Banana) to calculate packing readiness.";
            return;
        }

        var lines = _bomItems
            .Where(b => string.Equals(b.PackProductName, product, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (lines.Count == 0)
        {
            _lblBomCalcStatus.Text = "No BoM components defined for selected pack product.";
            return;
        }

        int targetBoxes = (int)_numTargetBoxes.Value;
        decimal costPerBox = lines.Sum(l => l.LineCostPerBox);
        decimal totalCost = costPerBox * targetBoxes;
        decimal estRevenue = targetBoxes * _numBoxSellPrice.Value;

        var invMap = _items.ToDictionary(i => i.ItemId);
        int maxPackable = int.MaxValue;
        var shortages = new List<string>();

        foreach (var l in lines)
        {
            if (l.QtyPerBox <= 0) continue;
            if (!l.InventoryItemId.HasValue || !invMap.TryGetValue(l.InventoryItemId.Value, out var inv))
            {
                maxPackable = 0;
                shortages.Add($"{l.ComponentName} (unlinked)");
                continue;
            }

            int canMake = (int)Math.Floor(inv.Quantity / l.QtyPerBox);
            if (canMake < maxPackable) maxPackable = canMake;

            decimal needed = l.QtyPerBox * targetBoxes;
            if (inv.Quantity < needed)
            {
                shortages.Add($"{l.ComponentName}: need {needed:N2}, have {inv.Quantity:N2}");
            }
        }

        if (maxPackable == int.MaxValue) maxPackable = 0;

        string shortageText = shortages.Count == 0
            ? "ALL BoM MATERIALS READY"
            : $"Shortages: {string.Join("; ", shortages)}";

        _lblBomCalcStatus.Text =
            $"BoM Cost/Box: PHP {costPerBox:N2}  |  {targetBoxes} Boxes Cost: PHP {totalCost:N2}  |  Est. Sales: PHP {estRevenue:N2}  |  Max Packable: {maxPackable} boxes  |  {shortageText}";
        _lblBomCalcStatus.ForeColor = shortages.Count == 0 ? UiHelpers.HeaderGreen : UiHelpers.DangerRed;
    }

    private void ExecutePackBoxes()
    {
        string? product = _cboCalcProduct.SelectedItem?.ToString();
        if (string.IsNullOrWhiteSpace(product))
        {
            UiHelpers.ShowWarning(this, "Select a Pack Product first.");
            return;
        }

        int boxes = (int)_numTargetBoxes.Value;
        string facility = _bomItems
            .FirstOrDefault(b => string.Equals(b.PackProductName, product, StringComparison.OrdinalIgnoreCase))
            ?.PackingFacility ?? "Packing House 1 - Main";

        try
        {
            _repo.ConsumeBomAndPack(product, boxes, facility, _numBoxSellPrice.Value);
            UiHelpers.ShowInfo(this,
                $"Packed {boxes} boxes of '{product}' at '{facility}'. BoM materials deducted from Inventory and logged as Stock In.");
            _onDataChanged();
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(this, "Pack Boxes (BoM) Error", ex);
        }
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
        _cboInvFacility.Text = item.PackingFacility;
        _numQuantity.Value = Math.Clamp(item.Quantity, _numQuantity.Minimum, _numQuantity.Maximum);
        _cboUnit.Text = item.Unit;
        _numUnitPrice.Value = Math.Clamp(item.UnitPrice, _numUnitPrice.Minimum, _numUnitPrice.Maximum);
        _numReorder.Value = Math.Clamp(item.ReorderLevel, _numReorder.Minimum, _numReorder.Maximum);
        _txtNotes.Text = item.Notes;
        UpdateItemEstimatedSales();
    }

    private void LoadSelectedBom()
    {
        if (_gridBom.CurrentRow == null || _gridBom.CurrentRow.Cells["BomId"]?.Value is not int id)
        {
            return;
        }

        var bom = _bomItems.FirstOrDefault(b => b.BomId == id);
        if (bom == null) return;

        _selectedBomId = bom.BomId;
        _cboPackProduct.Text = bom.PackProductName;
        _cboBomComponent.Text = bom.ComponentName;
        if (_cboBomInventory.DataSource is IEnumerable<OptionalChoice> choices)
        {
            var match = choices.FirstOrDefault(c => c.Id == bom.InventoryItemId);
            if (match != null) _cboBomInventory.SelectedItem = match;
        }
        _cboBomFacility.Text = bom.PackingFacility;
        _numQtyPerBox.Value = Math.Clamp(bom.QtyPerBox, _numQtyPerBox.Minimum, _numQtyPerBox.Maximum);
        _cboBomUnit.Text = bom.Unit;
        _numBomUnitCost.Value = Math.Clamp(bom.UnitCost, _numBomUnitCost.Minimum, _numBomUnitCost.Maximum);
        _txtBomNotes.Text = bom.Notes;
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
            PackingFacility = string.IsNullOrWhiteSpace(_cboInvFacility.Text) ? "Packing House 1 - Main" : _cboInvFacility.Text,
            Quantity = _numQuantity.Value,
            Unit = string.IsNullOrWhiteSpace(_cboUnit.Text) ? "pcs" : _cboUnit.Text,
            UnitPrice = _numUnitPrice.Value,
            ReorderLevel = _numReorder.Value,
            Notes = _txtNotes.Text
        };

        try
        {
            if (isNew) _repo.AddInventoryItem(item);
            else _repo.UpdateInventoryItem(item);
            ClearItemForm();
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
            ClearItemForm();
            _onDataChanged();
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(this, "Delete Item Error", ex);
        }
    }

    private void SaveBom(bool isNew)
    {
        if (string.IsNullOrWhiteSpace(_cboPackProduct.Text) || string.IsNullOrWhiteSpace(_cboBomComponent.Text))
        {
            UiHelpers.ShowWarning(this, "Pack Product and Component Name are required.");
            return;
        }

        if (_numQtyPerBox.Value <= 0)
        {
            UiHelpers.ShowWarning(this, "Qty / Box must be greater than 0.");
            return;
        }

        if (!isNew && !_selectedBomId.HasValue)
        {
            UiHelpers.ShowWarning(this, "Select a BoM line from the table first.");
            return;
        }

        var bom = new BomItem
        {
            BomId = _selectedBomId ?? 0,
            PackProductName = _cboPackProduct.Text,
            ComponentName = _cboBomComponent.Text,
            InventoryItemId = (_cboBomInventory.SelectedItem as OptionalChoice)?.Id,
            PackingFacility = string.IsNullOrWhiteSpace(_cboBomFacility.Text) ? "Packing House 1 - Main" : _cboBomFacility.Text,
            QtyPerBox = _numQtyPerBox.Value,
            Unit = string.IsNullOrWhiteSpace(_cboBomUnit.Text) ? "pcs" : _cboBomUnit.Text,
            UnitCost = _numBomUnitCost.Value,
            Notes = _txtBomNotes.Text
        };

        try
        {
            if (isNew) _repo.AddBomItem(bom);
            else _repo.UpdateBomItem(bom);
            ClearBomForm();
            _onDataChanged();
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(this, "BoM Error", ex);
        }
    }

    private void DeleteBom()
    {
        if (!_selectedBomId.HasValue)
        {
            UiHelpers.ShowWarning(this, "Select a BoM line to delete.");
            return;
        }

        if (!UiHelpers.ConfirmDelete(this, $"BoM component '{_cboBomComponent.Text}'")) return;

        try
        {
            _repo.DeleteBomItem(_selectedBomId.Value);
            ClearBomForm();
            _onDataChanged();
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(this, "Delete BoM Error", ex);
        }
    }

    private void ClearItemForm()
    {
        _selectedItemId = null;
        _txtName.Clear();
        _cboCategory.SelectedIndex = 0;
        _cboInvFacility.SelectedIndex = 0;
        _numQuantity.Value = 0;
        _cboUnit.SelectedIndex = 0;
        _numUnitPrice.Value = 0;
        _numReorder.Value = 10;
        _txtNotes.Clear();
        UpdateItemEstimatedSales();
    }

    private void ClearBomForm()
    {
        _selectedBomId = null;
        _cboPackProduct.SelectedIndex = 0;
        _cboBomComponent.SelectedIndex = 0;
        if (_cboBomInventory.Items.Count > 0) _cboBomInventory.SelectedIndex = 0;
        _cboBomFacility.SelectedIndex = 0;
        _numQtyPerBox.Value = 1;
        _cboBomUnit.SelectedIndex = 0;
        _numBomUnitCost.Value = 0;
        _txtBomNotes.Clear();
    }

    private sealed record OptionalChoice(int? Id, string Label);
}
