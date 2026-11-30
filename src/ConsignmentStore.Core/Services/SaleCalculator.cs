using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;

namespace ConsignmentStore.Core.Services;

/// <summary>
/// Calculates the store commission and seller share for a sale.
/// Rule:
///   1. Commission = SalePrice * (CommissionBasisPoints / 10000), rounded once to the nearest cent (half away from zero).
///   2. SellerShare = SalePrice - Commission.
/// Example: $10.05 (1005 cents) at 10% (1000 bp) = 100.5 cents -> rounds to 101 cents ($1.01) commission and 904 cents ($9.04) seller share.
/// </summary>
public static class SaleCalculator
{
    public static long CalculateCommissionCents(long salePriceCents, int commissionBasisPoints)
    {
        decimal exactCommissionCents = salePriceCents * (decimal)commissionBasisPoints / 10_000m;
        decimal roundedCents = Math.Round(exactCommissionCents, 0, MidpointRounding.AwayFromZero);
        return (long)roundedCents;
    }

    public static SaleAmounts Calculate(long salePriceCents, int commissionBasisPoints)
    {
        if (!Money.IsValidPriceCents(salePriceCents))
        {
            throw new BusinessRuleException(
                $"The sale price must be greater than $0.00 and no more than {Money.Format(Money.MaxPriceCents)}.",
                "SalePrice");
        }

        if (!Money.IsValidBasisPoints(commissionBasisPoints))
        {
            throw new BusinessRuleException("The commission rate must be between 0% and 100%.", "CommissionRate");
        }

        long commissionCents = CalculateCommissionCents(salePriceCents, commissionBasisPoints);
        long sellerShareCents = salePriceCents - commissionCents;
        return new SaleAmounts(salePriceCents, commissionBasisPoints, commissionCents, sellerShareCents);
    }
}
