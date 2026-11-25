using System.Net.Mail;
using ConsignmentStore.Core.Data;
using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;

namespace ConsignmentStore.Core.Services;

/// <summary>Seller registration, editing, activation and per-seller history.</summary>
public sealed class SellerService
{
    public const int MaxNameLength = 100;
    public const int MaxPhoneLength = 30;
    public const int MaxEmailLength = 254;

    private readonly Database _db;
    private readonly TimeProvider _clock;
    private readonly SellerRepository _sellers = new();
    private readonly ItemRepository _items = new();
    private readonly SaleRepository _sales = new();
    private readonly PayoutRepository _payouts = new();

    public SellerService(Database db, TimeProvider clock)
    {
        _db = db;
        _clock = clock;
    }

    public List<Seller> Search(string? text = null, bool activeOnly = false)
    {
        using var connection = _db.OpenConnection();
        return _sellers.Search(connection, text, activeOnly);
    }

    public Seller GetSeller(long sellerId)
    {
        using var connection = _db.OpenConnection();
        return _sellers.GetById(connection, null, sellerId)
            ?? throw new BusinessRuleException("The selected seller no longer exists.");
    }

    public long AddSeller(SellerInput input)
    {
        SellerInput clean = Validate(input);
        using var connection = _db.OpenConnection();
        return _sellers.Insert(connection, null, clean, _clock.GetUtcNow());
    }

    /// <summary>
    /// Updates seller details. Changing the default rate only affects future listings:
    /// existing items keep their own rate and sales keep their saved amounts.
    /// </summary>
    public void UpdateSeller(long sellerId, SellerInput input)
    {
        SellerInput clean = Validate(input);
        using var connection = _db.OpenConnection();
        if (_sellers.Update(connection, null, sellerId, clean) != 1)
        {
            throw new BusinessRuleException("The selected seller no longer exists.");
        }
    }

    /// <summary>Deactivates/reactivates a seller. Records are never deleted.</summary>
    public void SetActive(long sellerId, bool isActive)
    {
        using var connection = _db.OpenConnection();
        if (_sellers.SetActive(connection, null, sellerId, isActive) != 1)
        {
            throw new BusinessRuleException("The selected seller no longer exists.");
        }
    }

    public List<Item> GetInventory(long sellerId)
    {
        using var connection = _db.OpenConnection();
        return _items.Search(connection, new ItemFilter { SellerId = sellerId });
    }

    public List<SaleRecord> GetSales(long sellerId)
    {
        using var connection = _db.OpenConnection();
        return _sales.Search(connection, null, null, sellerId, null);
    }

    public List<PayoutRecord> GetPayouts(long sellerId)
    {
        using var connection = _db.OpenConnection();
        return _payouts.Search(connection, null, null, sellerId);
    }

    public long GetUnpaidBalanceCents(long sellerId)
    {
        using var connection = _db.OpenConnection();
        return _sales.TotalUnpaidCents(connection, sellerId);
    }

    public static SellerInput Validate(SellerInput input)
    {
        string name = (input.FullName ?? string.Empty).Trim();
        if (name.Length == 0)
        {
            throw new BusinessRuleException("Enter the seller's full name.", nameof(SellerInput.FullName));
        }

        if (name.Length > MaxNameLength)
        {
            throw new BusinessRuleException($"The seller name can be at most {MaxNameLength} characters.", nameof(SellerInput.FullName));
        }

        string? phone = string.IsNullOrWhiteSpace(input.Phone) ? null : input.Phone.Trim();
        if (phone is not null)
        {
            if (phone.Length > MaxPhoneLength || !phone.All(c => char.IsDigit(c) || " ()-+.x".Contains(c, StringComparison.OrdinalIgnoreCase))
                || !phone.Any(char.IsDigit))
            {
                throw new BusinessRuleException("Enter a valid phone number (digits, spaces, ( ) - + . only).", nameof(SellerInput.Phone));
            }
        }

        string? email = string.IsNullOrWhiteSpace(input.Email) ? null : input.Email.Trim();
        if (email is not null)
        {
            bool valid = email.Length <= MaxEmailLength
                && MailAddress.TryCreate(email, out MailAddress? parsed)
                && parsed.Address == email
                && parsed.Host.Contains('.');
            if (!valid)
            {
                throw new BusinessRuleException("Enter a valid email address (for example name@example.com).", nameof(SellerInput.Email));
            }
        }

        if (!Money.IsValidBasisPoints(input.DefaultCommissionBasisPoints))
        {
            throw new BusinessRuleException("The default commission rate must be between 0% and 100%.", nameof(SellerInput.DefaultCommissionBasisPoints));
        }

        return new SellerInput
        {
            FullName = name,
            Phone = phone,
            Email = email,
            DefaultCommissionBasisPoints = input.DefaultCommissionBasisPoints,
        };
    }
}
