-- Simple SQLite schema for the Consignment Store & Payout System
-- Automatically executed on first launch by DatabaseHelper.InitializeDatabase().

CREATE TABLE IF NOT EXISTS ConsignmentItems (
    ItemId            INTEGER PRIMARY KEY AUTOINCREMENT,
    ItemCode          TEXT    NOT NULL COLLATE NOCASE UNIQUE,
    SellerName        TEXT    NOT NULL,
    SellerPhone       TEXT    NULL,
    ItemName          TEXT    NOT NULL,
    Category          TEXT    NOT NULL,
    Price             REAL    NOT NULL CHECK (Price > 0),
    CommissionRate    REAL    NOT NULL CHECK (CommissionRate >= 0 AND CommissionRate <= 100),
    StoreCommission   REAL    NOT NULL CHECK (StoreCommission >= 0),
    SellerPayout      REAL    NOT NULL CHECK (SellerPayout >= 0),
    Status            TEXT    NOT NULL DEFAULT 'Available'
                              CHECK (Status IN ('Available', 'Unpaid', 'Paid')),
    SoldAt            TEXT    NULL,
    PaidAt            TEXT    NULL,
    PaymentMethod     TEXT    NULL,
    CreatedAt         TEXT    NOT NULL
);

CREATE INDEX IF NOT EXISTS IX_ConsignmentItems_Status ON ConsignmentItems (Status);
CREATE INDEX IF NOT EXISTS IX_ConsignmentItems_SellerName ON ConsignmentItems (SellerName COLLATE NOCASE);
