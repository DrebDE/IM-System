# Consignment Store System

A simple .NET 10 Windows Forms + SQLite app for tracking consignment items, store commission, and seller payouts in Philippine Pesos (₱).

## How to Run

1. Open `ConsignmentStore.sln` in Visual Studio.
2. Press **F5** to build and run.

## Features

- Top summary boxes: Available items, Total sales, Store commission, and Owed to sellers (`₱`)
- Automatic item codes (`CS-101`, `CS-102`, ...)
- Add, update, and delete available consignment items
- Automatic store commission and seller payout calculation in Pesos (`₱`)
- Record sales (`Mark as sold`) and seller payouts (`Mark as paid` via `Cash`, `E-Wallet`, or `Bank Transfer`)
- Live search by code or seller and filter by status (`All statuses`, `Available`, `Unpaid`, `Paid`)
- Local SQLite database created automatically in `%LOCALAPPDATA%\ConsignmentStore\consignment_ph.db`
