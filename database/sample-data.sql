-- =====================================================================
-- Optional demo data for the Consignment Store Sales and Payout System.
--
-- Load it ONLY into a separate demo database, e.g.:
--   ConsignmentStore.exe --db "%TEMP%\consignment-demo.db" --sample-data
-- or simply:
--   ConsignmentStore.exe --sample-data      (uses %LOCALAPPDATA%\ConsignmentStore\consignment-demo.db)
--
-- The application refuses to load this script into a database that already
-- contains data. Timestamps are relative to "now" (UTC) so the dashboard
-- shows activity for today. All amounts are integer cents; rates are basis
-- points. Commission = round(price * bp / 10000, away from zero).
-- =====================================================================

-- Sellers ------------------------------------------------------------
INSERT INTO Sellers (SellerId, FullName, Phone, Email, DefaultCommissionBasisPoints, IsActive, CreatedAt) VALUES
 (1, 'Maria Santos', '(555) 010-1001', 'maria.santos@example.com', 2000, 1, strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-30 days')),
 (2, 'James Carter', '555-010-1002',   NULL,                       2500, 1, strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-28 days')),
 (3, 'Priya Patel',  '555.010.1003',   'priya.patel@example.com',  3000, 1, strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-25 days')),
 (4, 'Tom Nguyen',   '555 010 1004',   'tom.nguyen@example.com',   2000, 0, strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-20 days'));

-- Items (all listed as Available first; sales below mark them Sold) -----
INSERT INTO Items (ItemId, SellerId, ItemCode, Name, Category, Condition, AskingPriceCents, CommissionBasisPoints, Status, CreatedAt) VALUES
 (1,  1, 'CS-1001', 'Leather Handbag',  'Accessories',  'Like New',   8500, 2000, 'Available', strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-14 days')),
 (2,  1, 'CS-1002', 'Denim Jacket',     'Clothing',     'Good',       4500, 2000, 'Available', strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-14 days')),
 (3,  1, 'CS-1003', 'Silk Scarf',       'Accessories',  'New',        2500, 2000, 'Available', strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-13 days')),
 (4,  2, 'CS-1004', 'Oak Side Table',   'Furniture',    'Good',      12000, 2500, 'Available', strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-13 days')),
 (5,  2, 'CS-1005', 'Table Lamp',       'Home Decor',   'Very Good',  3500, 2500, 'Available', strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-12 days')),
 (6,  2, 'CS-1006', 'Vintage Camera',   'Electronics',  'Fair',       6000, 2500, 'Available', strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-12 days')),
 (7,  3, 'CS-1007', 'Wool Coat',        'Clothing',     'Like New',   9500, 3000, 'Available', strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-12 days')),
 (8,  3, 'CS-1008', 'Ceramic Vase',     'Home Decor',   'New',        1005, 1000, 'Available', strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-11 days')),
 (9,  3, 'CS-1009', 'Board Game Set',   'Toys & Games', 'Good',       2000, 3000, 'Available', strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-11 days')),
 (10, 4, 'CS-1010', 'Mountain Bike',    'Sports',       'Good',      25000, 2000, 'Available', strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-11 days')),
 (11, 4, 'CS-1011', 'Tennis Racket',    'Sports',       'Fair',       3000, 2000, 'Available', strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-11 days')),
 (12, 3, 'CS-1012', 'Promo Tote Bag',   'Accessories',  'New',         500, 10000, 'Available', strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-10 days'));

-- Sales (amounts saved at sale time) ------------------------------------
--  1: CS-1001  $80.00 @ 20%  -> $16.00 / $64.00   (paid in payout 1)
--  2: CS-1007  $95.00 @ 30%  -> $28.50 / $66.50   (paid in payout 2)
--  3: CS-1010 $240.00 @ 20%  -> $48.00 / $192.00  (unpaid, inactive seller)
--  4: CS-1012   $5.00 @ 100% ->  $5.00 / $0.00    (no payout due)
--  5: CS-1008  $10.05 @ 10%  ->  $1.01 / $9.04    (unpaid; 100.5 cents rounds to 101)
--  6: CS-1002  $42.00 @ 20%  ->  $8.40 / $33.60   (unpaid)
--  7: CS-1004 $110.00 @ 25%  -> $27.50 / $82.50   (unpaid, sold today)
INSERT INTO Sales (SaleId, ItemId, SoldAt, SalePriceCents, CommissionBasisPoints, CommissionCents, SellerShareCents) VALUES
 (1, 1,  strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-7 days'),  8000,  2000, 1600, 6400),
 (2, 7,  strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-9 days'),  9500,  3000, 2850, 6650),
 (3, 10, strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-5 days'), 24000,  2000, 4800, 19200),
 (4, 12, strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-4 days'),   500, 10000,  500, 0),
 (5, 8,  strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-3 days'),  1005,  1000,  101, 904),
 (6, 2,  strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-2 days'),  4200,  2000,  840, 3360),
 (7, 4,  strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-1 minutes'), 11000, 2500, 2750, 8250);

UPDATE Items SET Status = 'Sold', UpdatedAt = (SELECT SoldAt FROM Sales WHERE Sales.ItemId = Items.ItemId)
WHERE ItemId IN (1, 2, 4, 7, 8, 10, 12);

UPDATE Items SET Status = 'Withdrawn', UpdatedAt = strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-6 days')
WHERE ItemId = 6;

-- Payouts (money paid outside the application) ---------------------------
INSERT INTO Payouts (PayoutId, SellerId, PaidAt, TotalAmountCents, PaymentMethod, ReferenceOrNote) VALUES
 (1, 1, strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-6 days'), 6400, 'Cash',  'Receipt A-100'),
 (2, 3, strftime('%Y-%m-%dT%H:%M:%fZ', 'now', '-8 days'), 6650, 'Check', 'Check #2045');

INSERT INTO PayoutLines (PayoutId, SaleId) VALUES
 (1, 1),
 (2, 2);
