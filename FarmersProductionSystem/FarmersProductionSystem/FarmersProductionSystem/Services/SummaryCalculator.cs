using FarmersProductionSystem.Models;

namespace FarmersProductionSystem.Services;

/// <summary>
/// Computes auto-summary metrics and per-crop production breakdowns from domain records.
/// </summary>
public static class SummaryCalculator
{
    public static DashboardSummary BuildDashboardSummary(
        IReadOnlyCollection<Plot> plots,
        IReadOnlyCollection<Crop> crops,
        IReadOnlyCollection<HarvestLog> harvests,
        IReadOnlyCollection<Expense> expenses,
        IReadOnlyCollection<Sale> sales,
        IReadOnlyCollection<InventoryItem> inventory)
    {
        var harvestByCrop = harvests
            .GroupBy(h => h.CropId)
            .ToDictionary(
                g => g.Key,
                g => (TotalKg: g.Sum(x => x.QuantityKg), Count: g.Count()));

        var salesByCrop = sales
            .Where(s => s.CropId.HasValue)
            .GroupBy(s => s.CropId!.Value)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(x => ComputeSaleTotal(x)));

        var expensesByCrop = expenses
            .Where(e => e.CropId.HasValue)
            .GroupBy(e => e.CropId!.Value)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(x => x.Amount));

        var breakdown = crops.Select(crop =>
        {
            harvestByCrop.TryGetValue(crop.CropId, out var h);
            salesByCrop.TryGetValue(crop.CropId, out decimal cropSales);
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
                TotalSalesAmount = cropSales,
                TotalExpenses = cropExpenses
            };
        })
        .OrderByDescending(r => r.TotalHarvestKg)
        .ThenBy(r => r.CropName)
        .ToList();

        return new DashboardSummary
        {
            TotalPlots = plots.Count,
            TotalHectares = plots.Sum(p => p.AreaHectares),
            TotalCrops = crops.Count,
            ActiveGrowingCrops = crops.Count(c => string.Equals(c.Status, "Growing", StringComparison.OrdinalIgnoreCase)),
            HarvestedCrops = crops.Count(c => string.Equals(c.Status, "Harvested", StringComparison.OrdinalIgnoreCase)),
            TotalHarvestKg = harvests.Sum(h => h.QuantityKg),
            TotalExpenses = expenses.Sum(e => e.Amount),
            TotalSales = sales.Sum(s => ComputeSaleTotal(s)),
            LowStockCount = inventory.Count(i => i.IsLowStock),
            CropBreakdown = breakdown
        };
    }

    public static decimal ComputeSaleTotal(Sale sale) =>
        sale.TotalAmount > 0m ? sale.TotalAmount : Math.Round(sale.QuantityKg * sale.PricePerKg, 2);
}
