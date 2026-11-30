namespace ConsignmentStore;

public class ConsignmentItem
{
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = "";
    public string SellerName { get; set; } = "";
    public string ItemName { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Price { get; set; }
    public decimal CommissionRate { get; set; }
    public decimal StoreCommission { get; set; }
    public decimal SellerPayout { get; set; }
    public string PaymentMethod { get; set; } = "";
    public string Status { get; set; } = "Available";
    public string SoldAt { get; set; } = "";
    public string PaidAt { get; set; } = "";
}
