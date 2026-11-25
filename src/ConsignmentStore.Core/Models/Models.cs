using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ConsignmentStore.Core.Models;

/// <summary>Format strings used by the display properties (consumed by the UI grid helper).</summary>
public static class DisplayFormats
{
    public const string Currency = "C2";
    public const string Percent = "0.00'%'";
    public const string LocalDateTime = "yyyy-MM-dd h:mm tt";
    public const string LocalDate = "yyyy-MM-dd";
}

public enum ItemStatus
{
    Available,
    Sold,
    Withdrawn,
}

/// <summary>A seller (consignor). Raw values are hidden from grids; display properties are shown.</summary>
public sealed class Seller
{
    [Browsable(false)] public long SellerId { get; set; }

    [DisplayName("Name")] public string FullName { get; set; } = string.Empty;

    [DisplayName("Phone")] public string? Phone { get; set; }

    [DisplayName("Email")] public string? Email { get; set; }

    [Browsable(false)] public int DefaultCommissionBasisPoints { get; set; }

    [Browsable(false)] public bool IsActive { get; set; } = true;

    [Browsable(false)] public DateTime CreatedAtUtc { get; set; }

    /// <summary>Unpaid balance (only populated by list queries).</summary>
    [Browsable(false)] public long UnpaidBalanceCents { get; set; }

    [DisplayName("Default Rate"), DisplayFormat(DataFormatString = DisplayFormats.Percent)]
    public decimal DefaultRate => DefaultCommissionBasisPoints / 100m;

    [DisplayName("Status")] public string StatusText => IsActive ? "Active" : "Inactive";

    [DisplayName("Unpaid Balance"), DisplayFormat(DataFormatString = DisplayFormats.Currency)]
    public decimal UnpaidBalance => UnpaidBalanceCents / 100m;

    [DisplayName("Registered"), DisplayFormat(DataFormatString = DisplayFormats.LocalDate)]
    public DateTime CreatedAtLocal => CreatedAtUtc.ToLocalTime();

    /// <summary>Text shown in combo boxes.</summary>
    [Browsable(false)]
    public string DisplayText => IsActive ? FullName : FullName + " (inactive)";

    public override string ToString() => DisplayText;
}

/// <summary>An inventory item, including sale details when it has been sold.</summary>
public sealed class Item
{
    [Browsable(false)] public long ItemId { get; set; }

    [DisplayName("Item Code")] public string ItemCode { get; set; } = string.Empty;

    [DisplayName("Name")] public string Name { get; set; } = string.Empty;

    [DisplayName("Category")] public string Category { get; set; } = string.Empty;

    [DisplayName("Condition")] public string Condition { get; set; } = string.Empty;

    [Browsable(false)] public long SellerId { get; set; }

    [DisplayName("Seller")] public string SellerName { get; set; } = string.Empty;

    [Browsable(false)] public bool SellerIsActive { get; set; }

    [Browsable(false)] public long AskingPriceCents { get; set; }

    [Browsable(false)] public int CommissionBasisPoints { get; set; }

    [Browsable(false)] public ItemStatus Status { get; set; }

    [Browsable(false)] public DateTime CreatedAtUtc { get; set; }

    [Browsable(false)] public DateTime? UpdatedAtUtc { get; set; }

    [Browsable(false)] public long? SaleId { get; set; }

    [Browsable(false)] public long? SalePriceCents { get; set; }

    [Browsable(false)] public DateTime? SoldAtUtc { get; set; }

    [DisplayName("Asking Price"), DisplayFormat(DataFormatString = DisplayFormats.Currency)]
    public decimal AskingPrice => AskingPriceCents / 100m;

    [DisplayName("Commission Rate"), DisplayFormat(DataFormatString = DisplayFormats.Percent)]
    public decimal CommissionRate => CommissionBasisPoints / 100m;

    [DisplayName("Status")] public string StatusText => Status.ToString();

    [DisplayName("Listed"), DisplayFormat(DataFormatString = DisplayFormats.LocalDate)]
    public DateTime CreatedAtLocal => CreatedAtUtc.ToLocalTime();

    [DisplayName("Sold For"), DisplayFormat(DataFormatString = DisplayFormats.Currency)]
    public decimal? SalePrice => SalePriceCents / 100m;

    [DisplayName("Sold At"), DisplayFormat(DataFormatString = DisplayFormats.LocalDateTime)]
    public DateTime? SoldAtLocal => SoldAtUtc?.ToLocalTime();

    [Browsable(false)] public string DisplayText => $"{ItemCode} - {Name}";

    public override string ToString() => DisplayText;
}

/// <summary>A recorded sale with item/seller/payout context. Amounts are the values saved at sale time.</summary>
public sealed class SaleRecord
{
    [DisplayName("Sale #")] public long SaleId { get; set; }

    [Browsable(false)] public DateTime SoldAtUtc { get; set; }

    [Browsable(false)] public long ItemId { get; set; }

    [DisplayName("Item Code")] public string ItemCode { get; set; } = string.Empty;

    [DisplayName("Item")] public string ItemName { get; set; } = string.Empty;

    [Browsable(false)] public long SellerId { get; set; }

    [DisplayName("Seller")] public string SellerName { get; set; } = string.Empty;

    [Browsable(false)] public long SalePriceCents { get; set; }

    [Browsable(false)] public int CommissionBasisPoints { get; set; }

    [Browsable(false)] public long CommissionCents { get; set; }

    [Browsable(false)] public long SellerShareCents { get; set; }

    [Browsable(false)] public long? PayoutId { get; set; }

    [DisplayName("Sold At"), DisplayFormat(DataFormatString = DisplayFormats.LocalDateTime)]
    public DateTime SoldAtLocal => SoldAtUtc.ToLocalTime();

    [DisplayName("Sale Price"), DisplayFormat(DataFormatString = DisplayFormats.Currency)]
    public decimal SalePrice => SalePriceCents / 100m;

    [DisplayName("Rate"), DisplayFormat(DataFormatString = DisplayFormats.Percent)]
    public decimal CommissionRate => CommissionBasisPoints / 100m;

    [DisplayName("Store Commission"), DisplayFormat(DataFormatString = DisplayFormats.Currency)]
    public decimal Commission => CommissionCents / 100m;

    [DisplayName("Seller Share"), DisplayFormat(DataFormatString = DisplayFormats.Currency)]
    public decimal SellerShare => SellerShareCents / 100m;

    [DisplayName("Payout")]
    public string PayoutStatus => PayoutId is { } id
        ? $"Paid (payout #{id})"
        : SellerShareCents > 0 ? "Unpaid" : "No payout due";
}

/// <summary>A recorded payout with summary of the sales it covers.</summary>
public sealed class PayoutRecord
{
    [DisplayName("Payout #")] public long PayoutId { get; set; }

    [Browsable(false)] public DateTime PaidAtUtc { get; set; }

    [Browsable(false)] public long SellerId { get; set; }

    [DisplayName("Seller")] public string SellerName { get; set; } = string.Empty;

    [Browsable(false)] public long TotalAmountCents { get; set; }

    [DisplayName("Payment Method")] public string PaymentMethod { get; set; } = string.Empty;

    [DisplayName("Reference / Note")] public string? ReferenceOrNote { get; set; }

    [DisplayName("Sales")] public int SaleCount { get; set; }

    [DisplayName("Included Sales")] public string IncludedSales { get; set; } = string.Empty;

    [DisplayName("Paid At"), DisplayFormat(DataFormatString = DisplayFormats.LocalDateTime)]
    public DateTime PaidAtLocal => PaidAtUtc.ToLocalTime();

    [DisplayName("Amount"), DisplayFormat(DataFormatString = DisplayFormats.Currency)]
    public decimal TotalAmount => TotalAmountCents / 100m;
}

/// <summary>A seller's outstanding (unpaid) balance.</summary>
public sealed class SellerBalance
{
    [Browsable(false)] public long SellerId { get; set; }

    [DisplayName("Seller")] public string SellerName { get; set; } = string.Empty;

    [Browsable(false)] public bool IsActive { get; set; }

    [DisplayName("Phone")] public string? Phone { get; set; }

    [DisplayName("Unpaid Sales")] public int UnpaidSaleCount { get; set; }

    [Browsable(false)] public long UnpaidBalanceCents { get; set; }

    [Browsable(false)] public DateTime? OldestUnpaidSaleUtc { get; set; }

    [DisplayName("Status")] public string StatusText => IsActive ? "Active" : "Inactive";

    [DisplayName("Balance Owed"), DisplayFormat(DataFormatString = DisplayFormats.Currency)]
    public decimal UnpaidBalance => UnpaidBalanceCents / 100m;

    [DisplayName("Oldest Unpaid Sale"), DisplayFormat(DataFormatString = DisplayFormats.LocalDate)]
    public DateTime? OldestUnpaidSaleLocal => OldestUnpaidSaleUtc?.ToLocalTime();
}

public sealed class DashboardSummary
{
    public int AvailableItemCount { get; init; }
    public int ItemsSoldToday { get; init; }
    public long GrossSalesTodayCents { get; init; }
    public long TotalOwedToSellersCents { get; init; }
    public int SellersOwedCount { get; init; }
    public IReadOnlyList<SaleRecord> RecentSales { get; init; } = [];
}

public sealed class SalesSummary
{
    public DateOnly From { get; init; }
    public DateOnly To { get; init; }
    public int SaleCount { get; init; }
    public long GrossSalesCents { get; init; }
    public long StoreCommissionCents { get; init; }
    public long SellerEarningsCents { get; init; }
    public IReadOnlyList<SaleRecord> Sales { get; init; } = [];
}

public sealed class OutstandingBalancesReport
{
    public long TotalOwedCents { get; init; }
    public IReadOnlyList<SellerBalance> Sellers { get; init; } = [];
    public IReadOnlyList<SaleRecord> UnpaidSales { get; init; } = [];
}

public sealed class PayoutHistoryReport
{
    public DateOnly From { get; init; }
    public DateOnly To { get; init; }
    public long TotalPaidCents { get; init; }
    public IReadOnlyList<PayoutRecord> Payouts { get; init; } = [];
}

/// <summary>Result of the sale calculation shown in the preview and saved on the sale.</summary>
public readonly record struct SaleAmounts(long SalePriceCents, int CommissionBasisPoints, long CommissionCents, long SellerShareCents);

/// <summary>Snapshot of what a payout would cover, used for preview and stale-preview detection.</summary>
public sealed class PayoutPreview
{
    public long SellerId { get; init; }
    public string SellerName { get; init; } = string.Empty;
    public bool SellerIsActive { get; init; }
    public IReadOnlyList<SaleRecord> Sales { get; init; } = [];
    public long TotalCents { get; init; }
    public IReadOnlyList<long> SaleIds => Sales.Select(s => s.SaleId).ToList();
    public bool HasAmountDue => TotalCents > 0 && Sales.Count > 0;
}

public sealed class SellerInput
{
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public int DefaultCommissionBasisPoints { get; set; }
}

public sealed class ItemInput
{
    public string ItemCode { get; set; } = string.Empty;
    public long SellerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Condition { get; set; } = string.Empty;
    public long AskingPriceCents { get; set; }
    public int CommissionBasisPoints { get; set; }
}

public sealed class ItemFilter
{
    public string? SearchText { get; set; }
    public long? SellerId { get; set; }
    public string? Category { get; set; }
    public ItemStatus? Status { get; set; }
}

public sealed class SaleFilter
{
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
    public long? SellerId { get; set; }
    /// <summary>Matches item code or item name.</summary>
    public string? ItemText { get; set; }
}
