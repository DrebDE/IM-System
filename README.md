# Consignment Store Sales and Payout System

A complete Windows Forms desktop application (.NET 10 / C# / SQLite) for a single-store, single-computer consignment shop operating in USD. Staff can register consignors (sellers), manage inventory listings, record sales with exact cent-level commission splits, track unpaid seller balances, record external payouts, and run local-date financial reports.

## Prerequisites

- **Operating System:** Windows 10 or Windows 11
- **.NET SDK:** [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (`net10.0-windows` / `Microsoft.WindowsDesktop.App` 10)
- **IDE (optional):** Visual Studio 2022/2026 (with the *.NET desktop development* workload for the Windows Forms Designer) or Visual Studio Code with the C# Dev Kit extension

## Project Structure

- `ConsignmentStore.sln` — Visual Studio solution containing all three projects
- `database/schema.sql` — Authoritative SQLite schema (tables, constraints, indexes, and integrity triggers), embedded into `ConsignmentStore.Core` for automatic first-launch initialization
- `database/sample-data.sql` — Optional demo dataset loaded only into a separate demo database
- `src/ConsignmentStore.Core/` — Domain value helpers (`Money`, `DbTime`), models, parameterized SQLite repositories (`Data/`), and transactional business services (`Services/`)
- `src/ConsignmentStore.WinForms/` — Windows Forms desktop UI (`Forms/` and `Views/`), built with standard Designer-compatible controls
- `tests/ConsignmentStore.Tests/` — Automated xUnit verification suite covering core business rules, SQLite integrity, and STA WinForms UI workflows

## How to Build and Run

### From Visual Studio

1. Open `ConsignmentStore.sln`.
2. Set `ConsignmentStore.WinForms` as the startup project.
3. Press **F5** (or **Ctrl+F5**) to build and run the desktop application.

### From Visual Studio Code or Command Line

```powershell
# Build the entire solution
dotnet build ConsignmentStore.sln

# Run the Windows Forms application (uses default Local AppData database)
dotnet run --project src/ConsignmentStore.WinForms/ConsignmentStore.WinForms.csproj

# Run all automated core and WinForms UI verification tests
dotnet test ConsignmentStore.sln
```

### Launching with a Separate Demo or Verification Database

The application accepts optional command-line arguments so you can verify workflows or explore sample data without touching the live store database:

```powershell
# Launch with sample data in the default separate demo database:
# %LOCALAPPDATA%\ConsignmentStore\consignment-demo.db
dotnet run --project src/ConsignmentStore.WinForms/ConsignmentStore.WinForms.csproj -- --sample-data

# Launch with a custom verification database path:
dotnet run --project src/ConsignmentStore.WinForms/ConsignmentStore.WinForms.csproj -- --db "$env:TEMP\consignment-verify.db"

# Launch with sample data in a custom path:
dotnet run --project src/ConsignmentStore.WinForms/ConsignmentStore.WinForms.csproj -- --db "$env:TEMP\consignment-demo.db" --sample-data
```

> Sample data is refused if targeted at the default store database or a database that already contains records.

## Database Location and Data Integrity

- **Default Database Path:** `%LOCALAPPDATA%\ConsignmentStore\consignment.db`
- **Default Demo Database Path:** `%LOCALAPPDATA%\ConsignmentStore\consignment-demo.db`
- **View Active Path In-App:** Open **Help -> About / Database Path...** (or click **About / Database Info** in the bottom-left sidebar) to inspect, copy, or open the folder containing the active SQLite database file.
- **First Launch & Persistence:** The database file and schema are created automatically from `database/schema.sql` on first launch. Existing data is preserved on every subsequent launch.
- **Money & Precision Rules:**
  - All monetary amounts are stored as integer **cents** (USD) and commission rates as integer **basis points** (`20% = 2000 bp`, `0%–100%` with up to 2 decimal places).
  - Commission is computed with `decimal` arithmetic and rounded once to the nearest cent using midpoint rounding away from zero (`$10.05` at `10%` -> `$1.01` store commission and `$9.04` seller share).
  - Foreign keys (`PRAGMA foreign_keys = ON`) are enforced on every SQLite connection, all queries use parameterized SQL, and sales/payouts execute inside immediate transactions (`BEGIN IMMEDIATE`) with full rollback on any failure.
  - Timestamps are stored in UTC ISO-8601 format and displayed in local time; report date filters use inclusive local calendar dates.

## $50.00 Demo Walkthrough

To walk through the core consignment workflow from end to end in a clean verification database:

1. Launch against a separate database:
   ```powershell
   dotnet run --project src/ConsignmentStore.WinForms/ConsignmentStore.WinForms.csproj -- --db "$env:TEMP\consignment-50-demo.db"
   ```
2. **Register a Seller (20% default commission):**
   - Open **Sellers** -> click **Add Seller...**
   - Enter name (e.g., `Alex Morgan`), optional phone/email, and Default Commission `20.00` -> click **Add Seller**.
3. **List an Item:**
   - Open **Inventory** -> click **Add Item...**
   - Enter Item Code `DEMO-001`, select `Alex Morgan` (commission automatically prefills to `20.00%`), enter Item Name `Leather Bag`, Category `Accessories`, Condition `Like New`, Asking Price `50.00` -> click **Add Item**.
4. **Record the $50.00 Sale:**
   - Open **Sales** (or select `DEMO-001` in Inventory and click **Sell Item...**).
   - Confirm the Asking Price `50.00` is prefilled and the live preview shows:
     - **Sale Price:** `$50.00`
     - **Commission Rate:** `20.00%`
     - **Store Commission:** `$10.00`
     - **Seller Share:** `$40.00`
   - Click **Record Sale...** and confirm.
   - Verify in **Inventory** that `DEMO-001` is now `Sold`, in **Sellers** that `Alex Morgan` has an unpaid balance of `$40.00`, and in **Dashboard** that today's gross sales are `$50.00` and total owed to sellers is `$40.00`.
5. **Confirm Duplicate Sale Protection:**
   - In **Sales**, type `DEMO-001` into **Find by Item Code** and click **Find** — the app warns that the item has already been sold and refuses any second sale.
6. **Record the $40.00 Payout:**
   - Open **Payouts**, select `Alex Morgan` (`$40.00` owed), review the included sale (`DEMO-001`), select a Payment Method (e.g., `Cash`), optionally enter a reference/note, and click **Record Payout...** -> confirm.
   - Verify that `Alex Morgan` disappears from unpaid balances (`$0.00` balance) and the payout appears in **Payout History** linked to `DEMO-001`.
7. **Check Rate Preservation & Restart Persistence:**
   - Edit `Alex Morgan` in **Sellers** and change the default commission rate to `30.00%`. Verify that `DEMO-001` and its past sale keep `20.00%`, `$10.00` commission, and `$40.00` seller share.
   - Close and relaunch the application with the same `--db` path to confirm all data persists.
