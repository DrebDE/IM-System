# Consignment Store Sales and Payout System

A straightforward Windows Forms desktop application (.NET 10 / C# / SQLite) for a single-store, single-computer consignment shop operating in USD. Staff can register sellers, list inventory, record sales with exact cent-level commission splits, track unpaid balances, record payouts, and view local-date reports.

## Prerequisites

- **Operating System:** Windows 10 or Windows 11
- **.NET SDK:** [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (`net10.0-windows`)
- **IDE:** Visual Studio 2026 (with the *.NET desktop development* workload)

## How to Open, Build, and Run in Visual Studio

1. Double-click `ConsignmentStore.sln` (or in Visual Studio click **File -> Open -> Project/Solution...** and select `ConsignmentStore.sln`).
2. Confirm `ConsignmentStore.WinForms` is set as the startup project (bold in Solution Explorer).
3. Press **F5** to build and run the desktop application.
4. To open any screen in the Windows Forms Designer, double-click a file under `src/ConsignmentStore.WinForms/Forms` or `Views`.
5. To run the automated tests inside Visual Studio, open **Test -> Test Explorer** and click **Run All**.

### Command-Line Options (Demo / Verification Databases)

```powershell
# Run using the default Local AppData database
dotnet run --project src/ConsignmentStore.WinForms/ConsignmentStore.WinForms.csproj

# Run with optional sample data in a separate demo database
dotnet run --project src/ConsignmentStore.WinForms/ConsignmentStore.WinForms.csproj -- --sample-data

# Run against a custom verification database file
dotnet run --project src/ConsignmentStore.WinForms/ConsignmentStore.WinForms.csproj -- --db "$env:TEMP\consignment-verify.db"

# Run all automated tests
dotnet test ConsignmentStore.sln
```

## How the Code Works (Easy Explanation Guide)

The solution is split into two simple layers so UI code, business rules, and SQLite database code stay separate:

1. **Database Connection (`src/ConsignmentStore.Core/Data/Database.cs`)**
   - Builds a `SqliteConnectionStringBuilder` pointing at `%LOCALAPPDATA%\ConsignmentStore\consignment.db` (or a custom `--db` path) with `ForeignKeys = true`.
   - `OpenConnection()` opens a `SqliteConnection` and runs `PRAGMA foreign_keys = ON;` every single time so foreign keys are always enforced.
   - `Initialize()` checks `PRAGMA user_version;`. On first launch (`user_version = 0`), it runs `database/schema.sql` inside a transaction to create all five tables (`Sellers`, `Items`, `Sales`, `Payouts`, `PayoutLines`), indexes, and integrity triggers. On later launches (`user_version = 1`), it skips creation and preserves all saved data.
2. **Data Access Layer (`src/ConsignmentStore.Core/Data/*Repository.cs`)**
   - `SellerRepository`, `ItemRepository`, `SaleRepository`, and `PayoutRepository` each follow the standard ADO.NET pattern:
     1. Create a `SqliteCommand` from the open `SqliteConnection`.
     2. Set `command.CommandText` to a SQL query with `$parameter` placeholders (never string concatenation of user input).
     3. Bind every value with `command.Parameters.AddWithValue(...)`.
     4. Run `ExecuteNonQuery()`, `ExecuteScalar()`, or `ExecuteReader()` and copy columns into C# model objects (`Seller`, `Item`, `SaleRecord`, `PayoutRecord`).
3. **Business Services (`src/ConsignmentStore.Core/Services/*Service.cs`)**
   - Validate inputs and enforce store rules (`Money.TryParsePrice`, `Money.TryParseRate`, `SaleCalculator`).
   - `SaleService.RecordSale` inserts the `Sales` row and updates `Items.Status = 'Sold'` inside **one SQLite transaction** (`BeginTransaction(deferred: false)`). If anything fails, SQLite rolls back both changes automatically.
   - `PayoutService.RecordPayout` re-checks unpaid sales, inserts the `Payouts` header and `PayoutLines` links, verifies the linked sales belong to the seller and sum to the payout total, and commits in **one SQLite transaction**.
4. **Windows Forms UI (`src/ConsignmentStore.WinForms/`)**
   - `MainForm` hosts a standard `MenuStrip`, a 6-tab `TabControl` (`Dashboard`, `Sellers`, `Inventory`, `Sales`, `Payouts`, `Reports`), and a `StatusStrip`.
   - Each working screen uses a classic left-side `GroupBox` form + `Actions` buttons and a right-side `Search` / `Show All` / filter bar above read-only `DataGridView` tables.
   - Open **Help -> About / Database Path...** to view, copy, or open the folder of the active SQLite database file.

## Database Location and Money Rules

- **Default Database:** `%LOCALAPPDATA%\ConsignmentStore\consignment.db`
- **Default Demo Database:** `%LOCALAPPDATA%\ConsignmentStore\consignment-demo.db`
- **Money & Rates:** Stored as integer USD cents and integer basis points (`20% = 2000 bp`). Commission is calculated using `decimal` math and rounded once away from zero (`$10.05` at `10%` -> `$1.01` store commission, `$9.04` seller share).
- **Timestamps:** Saved in UTC ISO-8601 text and displayed in local time; report date filters use inclusive local calendar dates.

## $50.00 Demo Walkthrough

1. Launch against a separate database (or pass `--db "%TEMP%\consignment-50-demo.db"` in Visual Studio Debug arguments).
2. **Sellers tab:** Enter Full Name `Alex Morgan`, Default Commission `20.00`, and click **Add Seller**.
3. **Inventory tab:** Enter Item Code `DEMO-001`, choose `Alex Morgan` (commission prefills to `20.00`), Item Name `Leather Bag`, Category `Accessories`, Condition `Like New`, Asking Price `50.00`, and click **Add Item**.
4. **Sales tab:** Click `DEMO-001` in **Inventory** and click **Sell Selected Item** (or find `DEMO-001` on the **Sales** tab). Verify the preview shows Sale Price `$50.00`, Rate `20.00%`, Store Commission `$10.00`, and Seller Share `$40.00`, then click **Record Sale** and confirm.
5. **Duplicate Sale Check:** Type `DEMO-001` in **Find by Item Code** and click **Find** — the app warns that the item is already sold and prevents a second sale.
6. **Payouts tab:** Select `Alex Morgan` (`$40.00` owed), choose Payment Method `Cash`, optionally add a note, and click **Record Payout** -> confirm. The unpaid balance becomes `$0.00` and the payout appears in **Payout History** linked to `DEMO-001`.
7. **Rate Preservation & Restart:** On the **Sellers** tab, click `Alex Morgan`, change Default Commission to `30.00`, and click **Update Seller**. Existing item rates and the past `$50.00` sale keep `20.00%` (`$10.00` / `$40.00`). Close and reopen the app to verify all records persist.
