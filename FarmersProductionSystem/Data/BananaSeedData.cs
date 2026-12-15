using FarmersProductionSystem.Models;

namespace FarmersProductionSystem.Data;

/// <summary>
/// Standard banana plantation reference lists and default seed dataset.
/// </summary>
public static class BananaSeedData
{
    public static readonly string[] BananaVarieties =
    [
        "Cavendish (Grand Nain)",
        "Lakatan",
        "Latundan",
        "Saba / Cardava",
        "Señorita"
    ];

    public static readonly string[] PackingFacilities =
    [
        "Packing House 1 - Main",
        "Packing House 2 - North",
        "Cold Storage & Ripening Area",
        "Field Sorting Shed",
        "Packaging Materials Bodega"
    ];

    public static readonly string[] ExpenseCategories =
    [
        "Suckers / Tissue Culture",
        "Fertilizer",
        "Fungicide / Sigatoka Control",
        "Bunch Bagging & Propping",
        "Harvesting Labor",
        "Packing House Labor",
        "Packaging Materials (BoM)",
        "Irrigation",
        "Fuel & Equipment",
        "Transport & Cold Chain",
        "Other"
    ];

    public static readonly string[] InventoryCategories =
    [
        "Banana Stock (Packed / Fresh)",
        "BoM - Packaging Boxes",
        "BoM - EPE Foam",
        "BoM - PE Liner Bag",
        "Fertilizer",
        "Fungicide & Pesticide",
        "Planting Materials",
        "Tools & Equipment",
        "Fuel"
    ];

    public static readonly string[] BomComponentPresets =
    [
        "Packaging Boxes",
        "EPE Foam",
        "Polyethylene (PE) Liner Bag",
        "Banana (Fresh Harvest)"
    ];

    public static LocalDatabaseSnapshot CreateDefaultSnapshot() => new()
    {
        Plots =
        [
            new Plot
            {
                PlotId = 1,
                PlotName = "Block A - North Slope",
                Location = "Sector 1 - Barangay Maligaya",
                AreaHectares = 3.50m,
                SoilType = "Alluvial Loam",
                Notes = "Export Cavendish block with overhead cableway to Packing House 1",
                CreatedAt = new DateTime(2026, 1, 15)
            },
            new Plot
            {
                PlotId = 2,
                PlotName = "Block B - River Flat",
                Location = "Sector 2 - Barangay San Isidro",
                AreaHectares = 2.20m,
                SoilType = "Silty Clay Loam",
                Notes = "Drip-irrigated Lakatan block",
                CreatedAt = new DateTime(2026, 2, 10)
            },
            new Plot
            {
                PlotId = 3,
                PlotName = "Block C - East Terrace",
                Location = "Sector 3 - Barangay Mabuhay",
                AreaHectares = 2.80m,
                SoilType = "Volcanic Sandy Loam",
                Notes = "High-density Saba / Cardava block",
                CreatedAt = new DateTime(2026, 3, 5)
            }
        ],
        Crops =
        [
            new Crop
            {
                CropId = 1,
                PlotId = 1,
                PlotName = "Block A - North Slope",
                CropName = "Banana",
                Variety = "Cavendish (Grand Nain)",
                PlantedDate = new DateTime(2026, 2, 1),
                ExpectedHarvestDate = new DateTime(2026, 11, 15),
                Status = "Harvested",
                Notes = "1,850 mats/ha; blue bunch bags applied at shooting"
            },
            new Crop
            {
                CropId = 2,
                PlotId = 2,
                PlotName = "Block B - River Flat",
                CropName = "Banana",
                Variety = "Lakatan",
                PlantedDate = new DateTime(2026, 3, 15),
                ExpectedHarvestDate = new DateTime(2026, 12, 20),
                Status = "Growing",
                Notes = "First ratoon cycle; deleafing every 2 weeks"
            },
            new Crop
            {
                CropId = 3,
                PlotId = 3,
                PlotName = "Block C - East Terrace",
                CropName = "Banana",
                Variety = "Saba / Cardava",
                PlantedDate = new DateTime(2026, 4, 10),
                ExpectedHarvestDate = new DateTime(2027, 1, 25),
                Status = "Growing",
                Notes = "Cooking banana block; hardy against wind"
            }
        ],
        HarvestLogs =
        [
            new HarvestLog
            {
                HarvestId = 1,
                CropId = 1,
                CropName = "Banana",
                PlotName = "Block A - North Slope",
                HarvestDate = new DateTime(2026, 11, 12),
                QuantityKg = 4200.00m,
                QualityGrade = "Class A (Export)",
                Notes = "168 bunches delivered via cableway to Packing House 1 - Main"
            },
            new HarvestLog
            {
                HarvestId = 2,
                CropId = 1,
                CropName = "Banana",
                PlotName = "Block A - North Slope",
                HarvestDate = new DateTime(2026, 11, 24),
                QuantityKg = 3150.00m,
                QualityGrade = "Class A (Export)",
                Notes = "126 bunches harvested; washed in de-latexing tank"
            },
            new HarvestLog
            {
                HarvestId = 3,
                CropId = 2,
                CropName = "Banana",
                PlotName = "Block B - River Flat",
                HarvestDate = new DateTime(2026, 12, 2),
                QuantityKg = 1480.00m,
                QualityGrade = "Class B (Domestic)",
                Notes = "Early selective harvest sent to Packing House 2 - North"
            }
        ],
        Expenses =
        [
            new Expense
            {
                ExpenseId = 1,
                PlotId = 1,
                PlotName = "Block A - North Slope",
                CropId = 1,
                CropName = "Banana",
                ExpenseDate = new DateTime(2026, 2, 1),
                Category = "Suckers / Tissue Culture",
                Description = "Cavendish tissue-cultured plantlets (2,500 pcs)",
                Amount = 37500.00m
            },
            new Expense
            {
                ExpenseId = 2,
                PlotId = 1,
                PlotName = "Block A - North Slope",
                CropId = 1,
                CropName = "Banana",
                ExpenseDate = new DateTime(2026, 7, 14),
                Category = "Fertilizer",
                Description = "Urea 46-0-0 & Muriate of Potash (0-0-60) basal + side-dress",
                Amount = 24800.00m
            },
            new Expense
            {
                ExpenseId = 3,
                PlotId = 2,
                PlotName = "Block B - River Flat",
                CropId = 2,
                CropName = "Banana",
                ExpenseDate = new DateTime(2026, 9, 18),
                Category = "Fungicide / Sigatoka Control",
                Description = "Black Sigatoka foliar spray & sticker",
                Amount = 9400.00m
            },
            new Expense
            {
                ExpenseId = 4,
                PlotId = 1,
                PlotName = "Block A - North Slope",
                CropId = 1,
                CropName = "Banana",
                ExpenseDate = new DateTime(2026, 11, 12),
                Category = "Packing House Labor",
                Description = "De-handing, washing, alum treatment & boxing crew",
                Amount = 14200.00m
            },
            new Expense
            {
                ExpenseId = 5,
                PlotId = null,
                PlotName = "",
                CropId = null,
                CropName = "",
                ExpenseDate = new DateTime(2026, 11, 15),
                Category = "Packaging Materials (BoM)",
                Description = "Corrugated boxes, EPE foam sheets & PE liner bags restock",
                Amount = 28500.00m
            }
        ],
        StockMovements =
        [
            new StockMovement
            {
                MovementId = 1,
                MovementDate = new DateTime(2026, 11, 12),
                MovementType = "Stock In",
                PackingFacility = "Packing House 1 - Main",
                ItemCategory = "Packed Bananas",
                ItemName = "Cavendish Export Box (13.5 kg)",
                CropId = 1,
                CropName = "Banana",
                HarvestId = 1,
                PartyName = "Block A Harvest & Packing Line 1",
                Quantity = 280.00m,
                Unit = "boxes",
                UnitPrice = 680.00m,
                TotalValue = 190400.00m,
                Notes = "Packed from Harvest #1 (13.5 kg net/box)"
            },
            new StockMovement
            {
                MovementId = 2,
                MovementDate = new DateTime(2026, 11, 14),
                MovementType = "Stock Out",
                PackingFacility = "Packing House 1 - Main",
                ItemCategory = "Packed Bananas",
                ItemName = "Cavendish Export Box (13.5 kg)",
                CropId = 1,
                CropName = "Banana",
                HarvestId = 1,
                PartyName = "Mindanao Export Reefer Van #04",
                Quantity = 200.00m,
                Unit = "boxes",
                UnitPrice = 680.00m,
                TotalValue = 136000.00m,
                Notes = "Dispatched to Davao container terminal"
            },
            new StockMovement
            {
                MovementId = 3,
                MovementDate = new DateTime(2026, 11, 25),
                MovementType = "Stock Out",
                PackingFacility = "Cold Storage & Ripening Area",
                ItemCategory = "Packed Bananas",
                ItemName = "Cavendish Class A (13.5 kg Box)",
                CropId = 1,
                CropName = "Banana",
                HarvestId = 2,
                PartyName = "Metro Supermarket Cold Chain",
                Quantity = 150.00m,
                Unit = "boxes",
                UnitPrice = 700.00m,
                TotalValue = 105000.00m,
                Notes = "Ethylene-ripened batch dispatched"
            },
            new StockMovement
            {
                MovementId = 4,
                MovementDate = new DateTime(2026, 12, 2),
                MovementType = "Stock In",
                PackingFacility = "Packing House 2 - North",
                ItemCategory = "Fresh Harvested Bananas",
                ItemName = "Lakatan Banana (Fresh Harvested)",
                CropId = 2,
                CropName = "Banana",
                HarvestId = 3,
                PartyName = "Block B Harvest Crew",
                Quantity = 1480.00m,
                Unit = "kg",
                UnitPrice = 52.00m,
                TotalValue = 76960.00m,
                Notes = "Received at sorting & grading table"
            },
            new StockMovement
            {
                MovementId = 5,
                MovementDate = new DateTime(2026, 12, 3),
                MovementType = "Stock Out",
                PackingFacility = "Packing House 2 - North",
                ItemCategory = "Packed Bananas",
                ItemName = "Lakatan Domestic Box (15 kg)",
                CropId = 2,
                CropName = "Banana",
                HarvestId = 3,
                PartyName = "Public Market Wholesaler #12",
                Quantity = 42.00m,
                Unit = "boxes",
                UnitPrice = 780.00m,
                TotalValue = 32760.00m,
                Notes = "Delivered via closed truck"
            }
        ],
        InventoryItems =
        [
            new InventoryItem
            {
                ItemId = 1,
                ItemName = "Cavendish Export Box (13.5 kg)",
                Category = "Banana Stock (Packed / Fresh)",
                PackingFacility = "Cold Storage & Ripening Area",
                Quantity = 120.00m,
                Unit = "boxes",
                UnitPrice = 680.00m,
                ReorderLevel = 50.00m,
                LastUpdated = new DateTime(2026, 12, 5, 9, 30, 0),
                Notes = "Ready for reefer dispatch (est. sales value)"
            },
            new InventoryItem
            {
                ItemId = 2,
                ItemName = "Banana (Cavendish Fresh)",
                Category = "Banana Stock (Packed / Fresh)",
                PackingFacility = "Packing House 1 - Main",
                Quantity = 1620.00m,
                Unit = "kg",
                UnitPrice = 42.00m,
                ReorderLevel = 500.00m,
                LastUpdated = new DateTime(2026, 12, 5, 10, 0, 0),
                Notes = "Washed hands awaiting export boxing"
            },
            new InventoryItem
            {
                ItemId = 3,
                ItemName = "Banana (Lakatan Fresh)",
                Category = "Banana Stock (Packed / Fresh)",
                PackingFacility = "Packing House 2 - North",
                Quantity = 850.00m,
                Unit = "kg",
                UnitPrice = 52.00m,
                ReorderLevel = 300.00m,
                LastUpdated = new DateTime(2026, 12, 5, 10, 15, 0),
                Notes = "Class A/B Lakatan ready for domestic crates"
            },
            new InventoryItem
            {
                ItemId = 4,
                ItemName = "Packaging Boxes (Corrugated 13.5kg)",
                Category = "BoM - Packaging Boxes",
                PackingFacility = "Packaging Materials Bodega",
                Quantity = 450.00m,
                Unit = "pcs",
                UnitPrice = 48.00m,
                ReorderLevel = 150.00m,
                LastUpdated = new DateTime(2026, 12, 5, 8, 0, 0),
                Notes = "5-ply ventilated banana export cartons"
            },
            new InventoryItem
            {
                ItemId = 5,
                ItemName = "EPE Foam Sheets",
                Category = "BoM - EPE Foam",
                PackingFacility = "Packaging Materials Bodega",
                Quantity = 900.00m,
                Unit = "pcs",
                UnitPrice = 6.50m,
                ReorderLevel = 300.00m,
                LastUpdated = new DateTime(2026, 12, 5, 8, 5, 0),
                Notes = "2mm EPE cushioning pads between banana hands"
            },
            new InventoryItem
            {
                ItemId = 6,
                ItemName = "Polyethylene (PE) Liner Bag",
                Category = "BoM - PE Liner Bag",
                PackingFacility = "Packaging Materials Bodega",
                Quantity = 120.00m,
                Unit = "pcs",
                UnitPrice = 4.50m,
                ReorderLevel = 150.00m,
                LastUpdated = new DateTime(2026, 12, 5, 8, 10, 0),
                Notes = "Low stock - vacuum/perforated PE inner bag"
            },
            new InventoryItem
            {
                ItemId = 7,
                ItemName = "Urea 46-0-0 Fertilizer",
                Category = "Fertilizer",
                PackingFacility = "Field Sorting Shed",
                Quantity = 18.00m,
                Unit = "bags",
                UnitPrice = 1450.00m,
                ReorderLevel = 8.00m,
                LastUpdated = new DateTime(2026, 12, 4, 14, 0, 0),
                Notes = "50kg bags for vegetative follower suckers"
            },
            new InventoryItem
            {
                ItemId = 8,
                ItemName = "Sigatoka Control Fungicide",
                Category = "Fungicide & Pesticide",
                PackingFacility = "Field Sorting Shed",
                Quantity = 4.00m,
                Unit = "liters",
                UnitPrice = 980.00m,
                ReorderLevel = 5.00m,
                LastUpdated = new DateTime(2026, 12, 4, 14, 10, 0),
                Notes = "Below reorder level - schedule replenishment"
            }
        ],
        BomItems =
        [
            new BomItem
            {
                BomId = 1,
                PackProductName = "Cavendish Export Box (13.5 kg)",
                ComponentName = "Packaging Boxes",
                InventoryItemId = 4,
                InventoryItemName = "Packaging Boxes (Corrugated 13.5kg)",
                PackingFacility = "Packing House 1 - Main",
                QtyPerBox = 1.00m,
                Unit = "pcs",
                UnitCost = 48.00m,
                Notes = "1 ventilated top/bottom corrugated carton per packed box"
            },
            new BomItem
            {
                BomId = 2,
                PackProductName = "Cavendish Export Box (13.5 kg)",
                ComponentName = "EPE Foam",
                InventoryItemId = 5,
                InventoryItemName = "EPE Foam Sheets",
                PackingFacility = "Packing House 1 - Main",
                QtyPerBox = 2.00m,
                Unit = "pcs",
                UnitCost = 6.50m,
                Notes = "2 protective EPE foam pads (cluster separator + top cushion)"
            },
            new BomItem
            {
                BomId = 3,
                PackProductName = "Cavendish Export Box (13.5 kg)",
                ComponentName = "Polyethylene (PE) Liner Bag",
                InventoryItemId = 6,
                InventoryItemName = "Polyethylene (PE) Liner Bag",
                PackingFacility = "Packing House 1 - Main",
                QtyPerBox = 1.00m,
                Unit = "pcs",
                UnitCost = 4.50m,
                Notes = "1 moisture-retaining PE liner bag per box"
            },
            new BomItem
            {
                BomId = 4,
                PackProductName = "Cavendish Export Box (13.5 kg)",
                ComponentName = "Banana (Fresh Harvest)",
                InventoryItemId = 2,
                InventoryItemName = "Banana (Cavendish Fresh)",
                PackingFacility = "Packing House 1 - Main",
                QtyPerBox = 13.50m,
                Unit = "kg",
                UnitCost = 35.00m,
                Notes = "13.50 kg net de-handed Cavendish bananas per export box"
            },
            new BomItem
            {
                BomId = 5,
                PackProductName = "Lakatan Domestic Box (15 kg)",
                ComponentName = "Packaging Boxes",
                InventoryItemId = 4,
                InventoryItemName = "Packaging Boxes (Corrugated 13.5kg)",
                PackingFacility = "Packing House 2 - North",
                QtyPerBox = 1.00m,
                Unit = "pcs",
                UnitCost = 48.00m,
                Notes = "1 carton per domestic Lakatan box"
            },
            new BomItem
            {
                BomId = 6,
                PackProductName = "Lakatan Domestic Box (15 kg)",
                ComponentName = "EPE Foam",
                InventoryItemId = 5,
                InventoryItemName = "EPE Foam Sheets",
                PackingFacility = "Packing House 2 - North",
                QtyPerBox = 1.00m,
                Unit = "pcs",
                UnitCost = 6.50m,
                Notes = "1 EPE foam layer"
            },
            new BomItem
            {
                BomId = 7,
                PackProductName = "Lakatan Domestic Box (15 kg)",
                ComponentName = "Polyethylene (PE) Liner Bag",
                InventoryItemId = 6,
                InventoryItemName = "Polyethylene (PE) Liner Bag",
                PackingFacility = "Packing House 2 - North",
                QtyPerBox = 1.00m,
                Unit = "pcs",
                UnitCost = 4.50m,
                Notes = "1 PE liner bag"
            },
            new BomItem
            {
                BomId = 8,
                PackProductName = "Lakatan Domestic Box (15 kg)",
                ComponentName = "Banana (Fresh Harvest)",
                InventoryItemId = 3,
                InventoryItemName = "Banana (Lakatan Fresh)",
                PackingFacility = "Packing House 2 - North",
                QtyPerBox = 15.00m,
                Unit = "kg",
                UnitCost = 40.00m,
                Notes = "15.00 kg fresh Lakatan hands per box"
            }
        ]
    };
}
