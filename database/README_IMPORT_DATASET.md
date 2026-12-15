# FarmersProduction_System — Banana Plantation (Local DB, Excel & MySQL Guide)

## 1. Local Database & Excel Workbook (Zero Setup)
- **Local File Database:** `database/banana_plantation_db.json` (used by default in `Local` storage mode—no MySQL server required).
- **Excel Workbook:** `database/FarmersProduction_System_Database.xlsx` contains **5 organized Phase tabs** with live Excel formulas:
  1. `Auto Summary` — KPIs (including **Total Estimated Sales for Inventory**), Packing Facility summary, and Banana Planting breakdown.
  2. `Phase 1 - Plots & Bananas` — Plantation Blocks/Plots and Banana Crop Plantings.
  3. `Phase 2 - Harvest Logs` — Banana Harvest Production Logs.
  4. `Phase 3 - Stock & Expenses` — Packing Facility **Stock In & Stock Out** and Plantation/Packing Expenses.
  5. `Phase 4 - Inventory & BoM` — Inventory (with **Estimated Sales** formulas) and **Bill of Materials (BoM)** for **Packaging Boxes, EPE Foam, Polyethylene (PE) Liner Bag, and Banana**.
- Inside the WinForms app, click **Export Excel (.xlsx)** anytime to regenerate an up-to-date workbook from your active database.

## 2. Optional MySQL Workbench Setup
1. Open **MySQL Workbench** and connect to your MySQL server (e.g., `localhost:3306`).
2. Open `01_schema.sql` and execute it to create `banana_plantation_db` and all Phase 1–4 tables + `vw_crop_production_summary`.
3. *(Optional)* Execute `02_seed_sample.sql` to populate the banana plantation sample dataset.
4. In the WinForms app, click **DB Settings**, change **Storage Mode** to `MySQL`, save, and click **Refresh All**.
