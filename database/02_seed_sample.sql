-- ============================================================================
-- Banana Plantation Sample Dataset (run AFTER 01_schema.sql)
-- Matches the default Local Database & Excel workbook seed dataset.
-- ============================================================================

USE banana_plantation_db;

INSERT INTO plots (plot_name, location, area_hectares, soil_type, notes) VALUES
('Block A - North Slope', 'Sector 1 - Barangay Maligaya', 3.50, 'Alluvial Loam', 'Export Cavendish block with overhead cableway to Packing House 1'),
('Block B - River Flat', 'Sector 2 - Barangay San Isidro', 2.20, 'Silty Clay Loam', 'Drip-irrigated Lakatan block'),
('Block C - East Terrace', 'Sector 3 - Barangay Mabuhay', 2.80, 'Volcanic Sandy Loam', 'High-density Saba / Cardava block');

INSERT INTO crops (plot_id, crop_name, variety, planted_date, expected_harvest_date, status, notes) VALUES
(1, 'Banana', 'Cavendish (Grand Nain)', '2026-02-01', '2026-11-15', 'Harvested', '1,850 mats/ha; blue bunch bags applied at shooting'),
(2, 'Banana', 'Lakatan', '2026-03-15', '2026-12-20', 'Growing', 'First ratoon cycle; deleafing every 2 weeks'),
(3, 'Banana', 'Saba / Cardava', '2026-04-10', '2027-01-25', 'Growing', 'Cooking banana block; hardy against wind');

INSERT INTO harvest_logs (crop_id, harvest_date, quantity_kg, quality_grade, notes) VALUES
(1, '2026-11-12', 4200.00, 'Class A (Export)', '168 bunches delivered via cableway to Packing House 1 - Main'),
(1, '2026-11-24', 3150.00, 'Class A (Export)', '126 bunches harvested; washed in de-latexing tank'),
(2, '2026-12-02', 1480.00, 'Class B (Domestic)', 'Early selective harvest sent to Packing House 2 - North');

INSERT INTO expenses (plot_id, crop_id, expense_date, category, description, amount) VALUES
(1, 1, '2026-02-01', 'Suckers / Tissue Culture', 'Cavendish tissue-cultured plantlets (2,500 pcs)', 37500.00),
(1, 1, '2026-07-14', 'Fertilizer', 'Urea 46-0-0 & Muriate of Potash (0-0-60) basal + side-dress', 24800.00),
(2, 2, '2026-09-18', 'Fungicide / Sigatoka Control', 'Black Sigatoka foliar spray & sticker', 9400.00),
(1, 1, '2026-11-12', 'Packing House Labor', 'De-handing, washing, alum treatment & boxing crew', 14200.00),
(NULL, NULL, '2026-11-15', 'Packaging Materials (BoM)', 'Corrugated boxes, EPE foam sheets & PE liner bags restock', 28500.00);

INSERT INTO stock_movements (movement_date, movement_type, packing_facility, item_category, item_name, crop_id, harvest_id, party_name, quantity, unit, unit_price, notes) VALUES
('2026-11-12', 'Stock In', 'Packing House 1 - Main', 'Packed Bananas', 'Cavendish Export Box (13.5 kg)', 1, 1, 'Block A Harvest & Packing Line 1', 280.00, 'boxes', 680.00, 'Packed from Harvest #1 (13.5 kg net/box)'),
('2026-11-14', 'Stock Out', 'Packing House 1 - Main', 'Packed Bananas', 'Cavendish Export Box (13.5 kg)', 1, 1, 'Mindanao Export Reefer Van #04', 200.00, 'boxes', 680.00, 'Dispatched to Davao container terminal'),
('2026-11-25', 'Stock Out', 'Cold Storage & Ripening Area', 'Packed Bananas', 'Cavendish Class A (13.5 kg Box)', 1, 2, 'Metro Supermarket Cold Chain', 150.00, 'boxes', 700.00, 'Ethylene-ripened batch dispatched'),
('2026-12-02', 'Stock In', 'Packing House 2 - North', 'Fresh Harvested Bananas', 'Lakatan Banana (Fresh Harvested)', 2, 3, 'Block B Harvest Crew', 1480.00, 'kg', 52.00, 'Received at sorting & grading table'),
('2026-12-03', 'Stock Out', 'Packing House 2 - North', 'Packed Bananas', 'Lakatan Domestic Box (15 kg)', 2, 3, 'Public Market Wholesaler #12', 42.00, 'boxes', 780.00, 'Delivered via closed truck');

INSERT INTO inventory_items (item_name, category, packing_facility, quantity, unit, unit_price, reorder_level, notes) VALUES
('Cavendish Export Box (13.5 kg)', 'Banana Stock (Packed / Fresh)', 'Cold Storage & Ripening Area', 120.00, 'boxes', 680.00, 50.00, 'Ready for reefer dispatch (est. sales value)'),
('Banana (Cavendish Fresh)', 'Banana Stock (Packed / Fresh)', 'Packing House 1 - Main', 1620.00, 'kg', 42.00, 500.00, 'Washed hands awaiting export boxing'),
('Banana (Lakatan Fresh)', 'Banana Stock (Packed / Fresh)', 'Packing House 2 - North', 850.00, 'kg', 52.00, 300.00, 'Class A/B Lakatan ready for domestic crates'),
('Packaging Boxes (Corrugated 13.5kg)', 'BoM - Packaging Boxes', 'Packaging Materials Bodega', 450.00, 'pcs', 48.00, 150.00, '5-ply ventilated banana export cartons'),
('EPE Foam Sheets', 'BoM - EPE Foam', 'Packaging Materials Bodega', 900.00, 'pcs', 6.50, 300.00, '2mm EPE cushioning pads between banana hands'),
('Polyethylene (PE) Liner Bag', 'BoM - PE Liner Bag', 'Packaging Materials Bodega', 120.00, 'pcs', 4.50, 150.00, 'Low stock - vacuum/perforated PE inner bag'),
('Urea 46-0-0 Fertilizer', 'Fertilizer', 'Field Sorting Shed', 18.00, 'bags', 1450.00, 8.00, '50kg bags for vegetative follower suckers'),
('Sigatoka Control Fungicide', 'Fungicide & Pesticide', 'Field Sorting Shed', 4.00, 'liters', 980.00, 5.00, 'Below reorder level - schedule replenishment');

INSERT INTO bom_items (pack_product_name, component_name, inventory_item_id, packing_facility, qty_per_box, unit, unit_cost, notes) VALUES
('Cavendish Export Box (13.5 kg)', 'Packaging Boxes', 4, 'Packing House 1 - Main', 1.00, 'pcs', 48.00, '1 ventilated top/bottom corrugated carton per packed box'),
('Cavendish Export Box (13.5 kg)', 'EPE Foam', 5, 'Packing House 1 - Main', 2.00, 'pcs', 6.50, '2 protective EPE foam pads (cluster separator + top cushion)'),
('Cavendish Export Box (13.5 kg)', 'Polyethylene (PE) Liner Bag', 6, 'Packing House 1 - Main', 1.00, 'pcs', 4.50, '1 moisture-retaining PE liner bag per box'),
('Cavendish Export Box (13.5 kg)', 'Banana (Fresh Harvest)', 2, 'Packing House 1 - Main', 13.50, 'kg', 35.00, '13.50 kg net de-handed Cavendish bananas per export box'),
('Lakatan Domestic Box (15 kg)', 'Packaging Boxes', 4, 'Packing House 2 - North', 1.00, 'pcs', 48.00, '1 carton per domestic Lakatan box'),
('Lakatan Domestic Box (15 kg)', 'EPE Foam', 5, 'Packing House 2 - North', 1.00, 'pcs', 6.50, '1 EPE foam layer'),
('Lakatan Domestic Box (15 kg)', 'Polyethylene (PE) Liner Bag', 6, 'Packing House 2 - North', 1.00, 'pcs', 4.50, '1 PE liner bag'),
('Lakatan Domestic Box (15 kg)', 'Banana (Fresh Harvest)', 3, 'Packing House 2 - North', 15.00, 'kg', 40.00, '15.00 kg fresh Lakatan hands per box');
