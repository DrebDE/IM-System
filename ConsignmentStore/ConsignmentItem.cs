namespace ConsignmentStore;

/// <summary>
/// Represents one consignment item row stored in SQLite.
/// </summary>
public class ConsignmentItem
{
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string SellerName { get; set; } = string.Empty;
    public string SellerPhone { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal CommissionRate { get; set; }
    public decimal StoreCommission { get; set; }
    public decimal SellerPayout { get; set; }
    public string Status { get; set; } = "Available"; // Available, Unpaid, or Paid
    public string SoldAt { get; set; } = string.Empty;
    public string PaidAt { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public string CreatedAt { get; set; } = string.Empty;
}
