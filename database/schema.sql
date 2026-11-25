-- =====================================================================
-- Consignment Store Sales and Payout System - SQLite schema (version 1)
--
-- This script is embedded in ConsignmentStore.Core and executed
-- automatically the first time a database file is opened. It is
-- idempotent (IF NOT EXISTS everywhere) and runs inside a transaction.
--
-- Conventions
--   * Money is stored as INTEGER cents (USD).
--   * Commission rates are stored as INTEGER basis points (2000 = 20%).
--   * Timestamps are stored as UTC ISO-8601 text: yyyy-MM-ddTHH:mm:ss.fffZ
--     (lexicographic order == chronological order).
--   * Foreign keys are enabled on every connection by the application.
-- =====================================================================

CREATE TABLE IF NOT EXISTS Sellers (
    SellerId                     INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName                     TEXT    NOT NULL CHECK (length(trim(FullName)) > 0),
    Phone                        TEXT    NULL,
    Email                        TEXT    NULL,
    DefaultCommissionBasisPoints INTEGER NOT NULL
                                 CHECK (DefaultCommissionBasisPoints BETWEEN 0 AND 10000),
    IsActive                     INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0, 1)),
    CreatedAt                    TEXT    NOT NULL
);

CREATE INDEX IF NOT EXISTS IX_Sellers_FullName ON Sellers (FullName COLLATE NOCASE);
CREATE INDEX IF NOT EXISTS IX_Sellers_Phone    ON Sellers (Phone);

CREATE TABLE IF NOT EXISTS Items (
    ItemId                INTEGER PRIMARY KEY AUTOINCREMENT,
    SellerId              INTEGER NOT NULL REFERENCES Sellers (SellerId) ON DELETE RESTRICT,
    -- COLLATE NOCASE + UNIQUE => item codes are unique regardless of letter case.
    ItemCode              TEXT    NOT NULL COLLATE NOCASE UNIQUE CHECK (length(trim(ItemCode)) > 0),
    Name                  TEXT    NOT NULL CHECK (length(trim(Name)) > 0),
    Category              TEXT    NOT NULL CHECK (length(trim(Category)) > 0),
    Condition             TEXT    NOT NULL CHECK (length(trim(Condition)) > 0),
    AskingPriceCents      INTEGER NOT NULL CHECK (AskingPriceCents > 0),
    CommissionBasisPoints INTEGER NOT NULL CHECK (CommissionBasisPoints BETWEEN 0 AND 10000),
    Status                TEXT    NOT NULL DEFAULT 'Available'
                          CHECK (Status IN ('Available', 'Sold', 'Withdrawn')),
    CreatedAt             TEXT    NOT NULL,
    UpdatedAt             TEXT    NULL
);

CREATE INDEX IF NOT EXISTS IX_Items_SellerId_Status ON Items (SellerId, Status);
CREATE INDEX IF NOT EXISTS IX_Items_Status          ON Items (Status);
CREATE INDEX IF NOT EXISTS IX_Items_Category        ON Items (Category COLLATE NOCASE);
CREATE INDEX IF NOT EXISTS IX_Items_CreatedAt       ON Items (CreatedAt);

CREATE TABLE IF NOT EXISTS Sales (
    SaleId                INTEGER PRIMARY KEY AUTOINCREMENT,
    -- UNIQUE: an item can be sold at most once.
    ItemId                INTEGER NOT NULL UNIQUE REFERENCES Items (ItemId) ON DELETE RESTRICT,
    SoldAt                TEXT    NOT NULL,
    SalePriceCents        INTEGER NOT NULL CHECK (SalePriceCents > 0),
    CommissionBasisPoints INTEGER NOT NULL CHECK (CommissionBasisPoints BETWEEN 0 AND 10000),
    CommissionCents       INTEGER NOT NULL CHECK (CommissionCents >= 0),
    SellerShareCents      INTEGER NOT NULL CHECK (SellerShareCents >= 0),
    CONSTRAINT CK_Sales_AmountsAddUp CHECK (CommissionCents + SellerShareCents = SalePriceCents)
);

CREATE INDEX IF NOT EXISTS IX_Sales_SoldAt ON Sales (SoldAt);

CREATE TABLE IF NOT EXISTS Payouts (
    PayoutId         INTEGER PRIMARY KEY AUTOINCREMENT,
    SellerId         INTEGER NOT NULL REFERENCES Sellers (SellerId) ON DELETE RESTRICT,
    PaidAt           TEXT    NOT NULL,
    TotalAmountCents INTEGER NOT NULL CHECK (TotalAmountCents > 0),
    PaymentMethod    TEXT    NOT NULL CHECK (length(trim(PaymentMethod)) > 0),
    ReferenceOrNote  TEXT    NULL
);

CREATE INDEX IF NOT EXISTS IX_Payouts_SellerId_PaidAt ON Payouts (SellerId, PaidAt);
CREATE INDEX IF NOT EXISTS IX_Payouts_PaidAt          ON Payouts (PaidAt);

CREATE TABLE IF NOT EXISTS PayoutLines (
    PayoutId INTEGER NOT NULL REFERENCES Payouts (PayoutId) ON DELETE RESTRICT,
    SaleId   INTEGER NOT NULL REFERENCES Sales (SaleId) ON DELETE RESTRICT,
    CONSTRAINT PK_PayoutLines PRIMARY KEY (PayoutId, SaleId),
    -- A sale can be included in at most one payout.
    CONSTRAINT UQ_PayoutLines_SaleId UNIQUE (SaleId)
);

-- ---------------------------------------------------------------------
-- Integrity triggers (defense in depth; the services enforce the same
-- rules and report friendly messages).
-- ---------------------------------------------------------------------

-- The seller assigned to an item is fixed after listing.
CREATE TRIGGER IF NOT EXISTS TR_Items_SellerIsFixed
BEFORE UPDATE OF SellerId ON Items
WHEN NEW.SellerId <> OLD.SellerId
BEGIN
    SELECT RAISE(ABORT, 'The seller assigned to an item cannot be changed.');
END;

-- Only available items can be edited (sold items keep their historical details).
CREATE TRIGGER IF NOT EXISTS TR_Items_OnlyAvailableEditable
BEFORE UPDATE OF ItemCode, Name, Category, Condition, AskingPriceCents, CommissionBasisPoints ON Items
WHEN OLD.Status <> 'Available'
BEGIN
    SELECT RAISE(ABORT, 'Only available items can be edited.');
END;

-- Status only moves Available -> Sold or Available -> Withdrawn.
CREATE TRIGGER IF NOT EXISTS TR_Items_StatusTransition
BEFORE UPDATE OF Status ON Items
WHEN NEW.Status <> OLD.Status AND OLD.Status <> 'Available'
BEGIN
    SELECT RAISE(ABORT, 'Only available items can change status.');
END;

-- An item can only be marked Sold when a sale row exists for it.
CREATE TRIGGER IF NOT EXISTS TR_Items_SoldRequiresSale
BEFORE UPDATE OF Status ON Items
WHEN NEW.Status = 'Sold' AND NOT EXISTS (SELECT 1 FROM Sales WHERE ItemId = NEW.ItemId)
BEGIN
    SELECT RAISE(ABORT, 'An item can only be marked Sold by recording a sale.');
END;

-- Only available items can be sold.
CREATE TRIGGER IF NOT EXISTS TR_Sales_ItemMustBeAvailable
BEFORE INSERT ON Sales
WHEN (SELECT Status FROM Items WHERE ItemId = NEW.ItemId) IS NOT 'Available'
BEGIN
    SELECT RAISE(ABORT, 'Only available items can be sold.');
END;

-- Recorded sales, payouts and payout lines are permanent history.
CREATE TRIGGER IF NOT EXISTS TR_Sales_NoUpdate
BEFORE UPDATE ON Sales
BEGIN
    SELECT RAISE(ABORT, 'Recorded sales cannot be changed.');
END;

CREATE TRIGGER IF NOT EXISTS TR_Sales_NoDelete
BEFORE DELETE ON Sales
BEGIN
    SELECT RAISE(ABORT, 'Recorded sales cannot be deleted.');
END;

CREATE TRIGGER IF NOT EXISTS TR_Payouts_NoUpdate
BEFORE UPDATE ON Payouts
BEGIN
    SELECT RAISE(ABORT, 'Recorded payouts cannot be changed.');
END;

CREATE TRIGGER IF NOT EXISTS TR_Payouts_NoDelete
BEFORE DELETE ON Payouts
BEGIN
    SELECT RAISE(ABORT, 'Recorded payouts cannot be deleted.');
END;

CREATE TRIGGER IF NOT EXISTS TR_PayoutLines_NoUpdate
BEFORE UPDATE ON PayoutLines
BEGIN
    SELECT RAISE(ABORT, 'Payout lines cannot be changed.');
END;

CREATE TRIGGER IF NOT EXISTS TR_PayoutLines_NoDelete
BEFORE DELETE ON PayoutLines
BEGIN
    SELECT RAISE(ABORT, 'Payout lines cannot be deleted.');
END;

-- A payout line must reference a sale with a positive seller share
-- that belongs to the payout's seller.
CREATE TRIGGER IF NOT EXISTS TR_PayoutLines_SaleMatchesSeller
BEFORE INSERT ON PayoutLines
WHEN NOT EXISTS (
    SELECT 1
    FROM Sales s
    JOIN Items i   ON i.ItemId = s.ItemId
    JOIN Payouts p ON p.PayoutId = NEW.PayoutId
    WHERE s.SaleId = NEW.SaleId
      AND i.SellerId = p.SellerId
      AND s.SellerShareCents > 0
)
BEGIN
    SELECT RAISE(ABORT, 'A payout line must reference a sale with a positive seller share for the payout seller.');
END;

PRAGMA user_version = 1;
