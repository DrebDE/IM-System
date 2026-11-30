# Consignment Store System

A simple .NET 10 Windows Forms + SQLite app for tracking consignment items, store commission, and seller payouts.

## How to Run

1. Open `ConsignmentStore.sln` in Visual Studio.
2. Press **F5** to build and run.

## Features

- Automatic item codes (`CS-101`, `CS-102`, ...)
- Add, update, and delete available consignment items
- Automatic store commission and seller payout calculation
- Record sales (`Mark as Sold`) and seller payouts (`Mark as Paid`) with payment method
- Search by code, seller, or item name, and filter by status (`All`, `Available`, `Unpaid`, `Paid`)
- Local SQLite database created automatically in `%LOCALAPPDATA%\ConsignmentStore\consignment_store.db`
