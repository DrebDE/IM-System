using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;

namespace ConsignmentStore.Core.Services;

/// <summary>
/// The sale money rule: commission = sale price x rate, rounded once to the nearest cent with
/// midpoint values rounded away from zero; seller share = sale price - rounded commission.
/// </summary>
public static class SaleCalculator
{
    public static long CalculateCommissionCents(long salePriceCents, int commissionBasisPoints)
    {
        decimal exact = salePriceCents * (decimal)commissionBasisPoints / 10_000m;
        return (long)Math.Round(exact, 0, MidpointRounding.AwayFromZero);
    }

    public static SaleAmounts Calculate(long salePriceCents, int commissionBasisPoints)
    {
        if (!Money.IsValidPriceCents(salePriceCents))
        {
            throw new BusinessRuleException(
                $"The sale price must be greater than $0.00 and no more than {Money.Format(Money.MaxPriceCents)}.", "SalePrice");
        }

        if (!Money.IsValidBasisPoints(commissionBasisPoints))
        {
            throw new BusinessRuleException("The commission rate must be between 0% and 100%.", "CommissionRate");
        }

        long commission = CalculateCommissionCents(salePriceCents, commissionBasisPoints);
        return new SaleAmounts(salePriceCents, commissionBasisPoints, commission, salePriceCents - commission);
    }
}
