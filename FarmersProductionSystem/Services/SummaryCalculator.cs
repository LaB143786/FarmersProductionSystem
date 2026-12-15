using FarmersProductionSystem.Models;

namespace FarmersProductionSystem.Services;

/// <summary>
/// Computes auto-summary metrics, per-crop production breakdowns, packing facility stock summaries,
/// and inventory estimated sales across Phases 1–4.
/// </summary>
public static class SummaryCalculator
{
    public static DashboardSummary BuildDashboardSummary(
        IReadOnlyCollection<Plot> plots,
        IReadOnlyCollection<Crop> crops,
        IReadOnlyCollection<HarvestLog> harvests,
        IReadOnlyCollection<Expense> expenses,
        IReadOnlyCollection<StockMovement> stockMovements,
        IReadOnlyCollection<InventoryItem> inventory,
        IReadOnlyCollection<BomItem>? bomItems = null)
    {
        var harvestByCrop = harvests
            .GroupBy(h => h.CropId)
            .ToDictionary(
                g => g.Key,
                g => (TotalKg: g.Sum(x => x.QuantityKg), Count: g.Count()));

        var stockOutByCrop = stockMovements
            .Where(m => m.CropId.HasValue && IsStockOut(m))
            .GroupBy(m => m.CropId!.Value)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(ComputeMovementTotal));

        var expensesByCrop = expenses
            .Where(e => e.CropId.HasValue)
            .GroupBy(e => e.CropId!.Value)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(x => x.Amount));

        var breakdown = crops.Select(crop =>
        {
            harvestByCrop.TryGetValue(crop.CropId, out var h);
            stockOutByCrop.TryGetValue(crop.CropId, out decimal cropStockOut);
            expensesByCrop.TryGetValue(crop.CropId, out decimal cropExpenses);

            return new CropProductionSummaryRow
            {
                CropId = crop.CropId,
                PlotName = crop.PlotName,
                CropName = crop.CropName,
                Variety = crop.Variety,
                Status = crop.Status,
                TotalHarvestKg = h.TotalKg,
                HarvestCount = h.Count,
                TotalStockOutValue = cropStockOut,
                TotalExpenses = cropExpenses
            };
        })
        .OrderByDescending(r => r.TotalHarvestKg)
        .ThenBy(r => r.CropName)
        .ToList();

        var facilityNames = stockMovements
            .Select(m => m.PackingFacility)
            .Concat(inventory.Select(i => i.PackingFacility))
            .Where(f => !string.IsNullOrWhiteSpace(f))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(f => f)
            .ToList();

        var facilityBreakdown = facilityNames.Select(facility =>
        {
            var moves = stockMovements
                .Where(m => string.Equals(m.PackingFacility, facility, StringComparison.OrdinalIgnoreCase))
                .ToList();
            var stockIns = moves.Where(IsStockIn).ToList();
            var stockOuts = moves.Where(IsStockOut).ToList();
            decimal invEstSales = inventory
                .Where(i => string.Equals(i.PackingFacility, facility, StringComparison.OrdinalIgnoreCase))
                .Sum(i => i.EstimatedSalesValue);

            return new PackingFacilitySummaryRow
            {
                PackingFacility = facility,
                StockInCount = stockIns.Count,
                StockInValue = stockIns.Sum(ComputeMovementTotal),
                StockOutCount = stockOuts.Count,
                StockOutValue = stockOuts.Sum(ComputeMovementTotal),
                InventoryEstimatedSales = invEstSales
            };
        }).ToList();

        decimal totalStockIn = stockMovements.Where(IsStockIn).Sum(ComputeMovementTotal);
        decimal totalStockOut = stockMovements.Where(IsStockOut).Sum(ComputeMovementTotal);

        return new DashboardSummary
        {
            TotalPlots = plots.Count,
            TotalHectares = plots.Sum(p => p.AreaHectares),
            TotalCrops = crops.Count,
            ActiveGrowingCrops = crops.Count(c =>
                string.Equals(c.Status, "Growing", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(c.Status, "Ratoon", StringComparison.OrdinalIgnoreCase)),
            HarvestedCrops = crops.Count(c => string.Equals(c.Status, "Harvested", StringComparison.OrdinalIgnoreCase)),
            TotalHarvestKg = harvests.Sum(h => h.QuantityKg),
            TotalExpenses = expenses.Sum(e => e.Amount),
            TotalStockInValue = totalStockIn,
            TotalStockOutValue = totalStockOut,
            TotalInventoryEstimatedSales = inventory.Sum(i => i.EstimatedSalesValue),
            LowStockCount = inventory.Count(i => i.IsLowStock),
            TotalBomComponents = bomItems?.Count ?? 0,
            CropBreakdown = breakdown,
            FacilityBreakdown = facilityBreakdown
        };
    }

    public static bool IsStockIn(StockMovement m) =>
        string.Equals(m.MovementType, "Stock In", StringComparison.OrdinalIgnoreCase);

    public static bool IsStockOut(StockMovement m) =>
        string.Equals(m.MovementType, "Stock Out", StringComparison.OrdinalIgnoreCase);

    public static decimal ComputeMovementTotal(StockMovement movement) =>
        movement.TotalValue > 0m ? movement.TotalValue : Math.Round(movement.Quantity * movement.UnitPrice, 2);
}
