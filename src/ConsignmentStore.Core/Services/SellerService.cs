using System.Net.Mail;
using ConsignmentStore.Core.Data;
using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using Microsoft.Data.Sqlite;

namespace ConsignmentStore.Core.Services;

/// <summary>Business rules for registering, editing, deactivating, and viewing sellers.</summary>
public sealed class SellerService
{
    public const int MaxNameLength = 100;
    public const int MaxPhoneLength = 30;
    public const int MaxEmailLength = 254;

    private readonly Database _db;
    private readonly TimeProvider _clock;
    private readonly SellerRepository _sellers = new SellerRepository();
    private readonly ItemRepository _items = new ItemRepository();
    private readonly SaleRepository _sales = new SaleRepository();
    private readonly PayoutRepository _payouts = new PayoutRepository();

    public SellerService(Database db, TimeProvider clock)
    {
        _db = db;
        _clock = clock;
    }

    public List<Seller> Search(string? text = null, bool activeOnly = false)
    {
        using SqliteConnection connection = _db.OpenConnection();
        return _sellers.Search(connection, text, activeOnly);
    }

    public Seller GetSeller(long sellerId)
    {
        using SqliteConnection connection = _db.OpenConnection();
        Seller? seller = _sellers.GetById(connection, null, sellerId);
        if (seller == null)
        {
            throw new BusinessRuleException("The selected seller no longer exists.");
        }

        return seller;
    }

    public long AddSeller(SellerInput input)
    {
        SellerInput clean = Validate(input);
        using SqliteConnection connection = _db.OpenConnection();
        return _sellers.Insert(connection, null, clean, _clock.GetUtcNow());
    }

    /// <summary>
    /// Updates seller details. Changing DefaultCommissionBasisPoints only affects new listings;
    /// existing items and past sales keep their saved rates.
    /// </summary>
    public void UpdateSeller(long sellerId, SellerInput input)
    {
        SellerInput clean = Validate(input);
        using SqliteConnection connection = _db.OpenConnection();
        int rowsUpdated = _sellers.Update(connection, null, sellerId, clean);
        if (rowsUpdated != 1)
        {
            throw new BusinessRuleException("The selected seller no longer exists.");
        }
    }

    /// <summary>Deactivates or reactivates a seller without deleting any linked records.</summary>
    public void SetActive(long sellerId, bool isActive)
    {
        using SqliteConnection connection = _db.OpenConnection();
        int rowsUpdated = _sellers.SetActive(connection, null, sellerId, isActive);
        if (rowsUpdated != 1)
        {
            throw new BusinessRuleException("The selected seller no longer exists.");
        }
    }

    public List<Item> GetInventory(long sellerId)
    {
        using SqliteConnection connection = _db.OpenConnection();
        ItemFilter filter = new ItemFilter();
        filter.SellerId = sellerId;
        return _items.Search(connection, filter);
    }

    public List<SaleRecord> GetSales(long sellerId)
    {
        using SqliteConnection connection = _db.OpenConnection();
        return _sales.Search(connection, null, null, sellerId, null);
    }

    public List<PayoutRecord> GetPayouts(long sellerId)
    {
        using SqliteConnection connection = _db.OpenConnection();
        return _payouts.Search(connection, null, null, sellerId);
    }

    public long GetUnpaidBalanceCents(long sellerId)
    {
        using SqliteConnection connection = _db.OpenConnection();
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
        if (phone != null)
        {
            if (phone.Length > MaxPhoneLength || !IsValidPhone(phone))
            {
                throw new BusinessRuleException("Enter a valid phone number (digits, spaces, ( ) - + . only).", nameof(SellerInput.Phone));
            }
        }

        string? email = string.IsNullOrWhiteSpace(input.Email) ? null : input.Email.Trim();
        if (email != null)
        {
            if (email.Length > MaxEmailLength || !IsValidEmail(email))
            {
                throw new BusinessRuleException("Enter a valid email address (for example name@example.com).", nameof(SellerInput.Email));
            }
        }

        if (!Money.IsValidBasisPoints(input.DefaultCommissionBasisPoints))
        {
            throw new BusinessRuleException("The default commission rate must be between 0% and 100%.", nameof(SellerInput.DefaultCommissionBasisPoints));
        }

        SellerInput clean = new SellerInput();
        clean.FullName = name;
        clean.Phone = phone;
        clean.Email = email;
        clean.DefaultCommissionBasisPoints = input.DefaultCommissionBasisPoints;
        return clean;
    }

    private static bool IsValidPhone(string phone)
    {
        bool hasDigit = false;
        foreach (char c in phone)
        {
            if (char.IsDigit(c))
            {
                hasDigit = true;
            }
            else if (" ()-+.xX".IndexOf(c) < 0)
            {
                return false;
            }
        }

        return hasDigit;
    }

    private static bool IsValidEmail(string email)
    {
        if (!MailAddress.TryCreate(email, out MailAddress? parsed))
        {
            return false;
        }

        return parsed.Address == email && parsed.Host.Contains('.');
    }
}
