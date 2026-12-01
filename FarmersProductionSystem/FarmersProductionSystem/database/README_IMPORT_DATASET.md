# MySQL Workbench Setup & Dataset Import Guide

## 1. Create the Database & Tables in MySQL Workbench
1. Open **MySQL Workbench** and connect to your MySQL server (e.g., `localhost:3306`).
2. Go to **File → Open SQL Script...** and open `01_schema.sql`.
3. Click the **Execute (lightning bolt)** icon to create `farmers_production_db` and all tables for Phases 1–3.
4. *(Optional)* Open and run `02_seed_sample.sql` if you want sample test records right away.

> **Shortcut:** You can also click **"DB Settings"** and **"Init DB Schema"** inside the WinForms app to test your MySQL connection and automatically create all tables!

## 2. Importing Your Dataset Later (CSV / Excel)
When you have your dataset ready (exported as `.csv` from Excel or Google Sheets):
1. In MySQL Workbench, expand **`farmers_production_db` → Tables**.
2. Right-click the target table (`plots`, `crops`, `harvest_logs`, `expenses`, `sales`, or `inventory_items`) and choose **Table Data Import Wizard**.
3. Select your `.csv` file and map the CSV columns to the matching table columns.
   - Use `YYYY-MM-DD` date format in CSV files for `planted_date`, `expected_harvest_date`, `harvest_date`, `expense_date`, and `sale_date`.
   - For `sales`, skip `total_amount` during import because MySQL automatically computes it (`quantity_kg * price_per_kg`).
4. Click **Refresh All** in the C# application to load the imported dataset immediately.
