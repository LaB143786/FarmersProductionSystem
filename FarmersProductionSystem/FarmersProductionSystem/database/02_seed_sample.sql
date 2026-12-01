-- ============================================================================
-- Optional Sample Dataset for Testing (run AFTER 01_schema.sql)
-- Replace or clear these rows once you import your real dataset in MySQL Workbench.
-- ============================================================================

USE farmers_production_db;

INSERT INTO plots (plot_name, location, area_hectares, soil_type, notes) VALUES
('North Paddy A', 'Barangay San Isidro', 2.50, 'Clay Loam', 'Irrigated lowland field'),
('East Ridge B', 'Barangay Mabuhay', 1.75, 'Sandy Loam', 'Well-drained vegetable beds'),
('South Orchard C', 'Barangay Maligaya', 3.00, 'Silty Loam', 'Drip irrigation installed');

INSERT INTO crops (plot_id, crop_name, variety, planted_date, expected_harvest_date, status, notes) VALUES
(1, 'Rice (Palay)', 'NSIC Rc222', '2026-07-15', '2026-11-05', 'Harvested', 'Wet season cropping'),
(2, 'Corn', 'Sweet Hybrid F1', '2026-09-01', '2026-12-10', 'Growing', 'Mid-vegetative stage'),
(2, 'Tomato', 'Diamante Max', '2026-09-20', '2026-12-01', 'Growing', 'Trellised rows'),
(3, 'Banana', 'Lakatan', '2026-03-10', '2026-12-20', 'Growing', 'Perennial block 1');

INSERT INTO harvest_logs (crop_id, harvest_date, quantity_kg, quality_grade, notes) VALUES
(1, '2026-11-02', 6400.00, 'Grade A', 'First batch dry grain'),
(1, '2026-11-06', 4850.00, 'Grade A', 'Second batch completion'),
(3, '2026-11-22', 420.50, 'Grade B', 'Early picking');

INSERT INTO expenses (plot_id, crop_id, expense_date, category, description, amount) VALUES
(1, 1, '2026-07-10', 'Seeds', 'Certified Palay seeds (4 bags)', 6800.00),
(1, 1, '2026-08-05', 'Fertilizer', 'Urea & Complete 14-14-14', 12500.00),
(2, 2, '2026-09-01', 'Labor', 'Land preparation & planting crew', 7500.00),
(2, 3, '2026-10-12', 'Pesticide', 'Organic fungicide spray', 2450.00);

INSERT INTO sales (crop_id, harvest_id, sale_date, buyer_name, quantity_kg, price_per_kg, notes) VALUES
(1, 1, '2026-11-08', 'San Isidro Rice Mill', 6000.00, 22.50, 'Delivered to mill'),
(3, 3, '2026-11-23', 'Public Market Stall #12', 400.00, 48.00, 'Fresh crates');

INSERT INTO inventory_items (item_name, category, quantity, unit, reorder_level, notes) VALUES
('Urea 46-0-0', 'Fertilizer', 12.00, 'bags', 5.00, 'Stored in dry shed'),
('Complete 14-14-14', 'Fertilizer', 4.00, 'bags', 6.00, 'Low stock - reorder soon'),
('NSIC Rc222 Palay Seed', 'Seeds', 150.00, 'kg', 50.00, 'Dry sealed sacks'),
('Organic Fungicide', 'Pesticide', 3.50, 'liters', 5.00, 'Below reorder level'),
('Knapsack Sprayer', 'Equipment', 4.00, 'units', 2.00, 'Checked and working');
