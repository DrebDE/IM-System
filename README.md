# Consignment Store System (.NET 10 WinForms + SQLite)

A clean, single-screen Windows Forms application for managing consignment store items, sales, commissions, and seller payouts using a local SQLite database.

## Project Files (Only 4 C# Files + 1 SQL Schema)

- `ConsignmentStore.sln` — Visual Studio solution (opens directly with `ConsignmentStore` as the startup project)
- `database/schema.sql` — SQLite table definition (`ConsignmentItems`)
- `ConsignmentStore/ConsignmentItem.cs` — Data model representing one row in the table
- `ConsignmentStore/DatabaseHelper.cs` — SQLite connection + parameterized SQL queries (Add, Update, Delete, Search, Mark as Sold, Mark as Paid)
- `ConsignmentStore/Form1.cs` & `Form1.Designer.cs` — Single Windows Forms screen (top summary/search bar, full-width table in the middle, horizontal item form on bottom-left, sale & payout panel on bottom-right)
- `ConsignmentStore/Program.cs` — App entry point that initializes SQLite and opens `Form1`

## How to Open and Run in Visual Studio

1. Double-click `ConsignmentStore.sln` to open it in **Visual Studio 2026**.
2. Press **F5** (or click the green **Start** button) to run the app.
3. To view/edit the UI in the Designer, double-click `Form1.cs` in Solution Explorer.

## How the Database Connection Works

- **Database file:** `%LOCALAPPDATA%\ConsignmentStore\consignment_store.db` (click the **Database Path** link in the bottom-right corner of the app to view it; pass `--db <path>` on the command line for a separate test database).
- **First launch:** `DatabaseHelper.InitializeDatabase()` automatically creates the folder and runs `schema.sql` inside a transaction, then seeds 6 starter items once (`PRAGMA user_version = 1`).
- **Later launches:** Existing data is always preserved.
- **Safety:** Every connection enables `PRAGMA foreign_keys = ON;` and every SQL command uses parameterized queries (`command.Parameters.AddWithValue(...)`).

## Quick Demo Steps

1. **Add an item:** Type Seller Name (`Alex Morgan`), Item Code (`CS-200`), Item Name (`Watch`), Price (`50.00`), Rate (`20`) → notice the live preview shows `Store Commission: $10.00` and `Seller Payout: $40.00` → click **Add Item**.
2. **Sell it:** Click the `CS-200` row in the table → click **Mark as Sold** → confirm. The row turns **red (`Unpaid`)** and **Owed to Sellers** increases by `$40.00`.
3. **Pay the seller:** Click the `CS-200` row again → pick `Cash` (or `Check`) → click **Mark as Paid** → confirm. The row turns **green (`Paid`)** and **Owed to Sellers** drops by `$40.00`.
4. **Search & Filter:** Type a code or seller name in the search box and click **Search**, use **Filter by Status** (`All`, `Available`, `Unpaid`, `Paid`), or click **Show All**.
