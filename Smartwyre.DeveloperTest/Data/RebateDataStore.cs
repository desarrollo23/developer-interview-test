using Smartwyre.DeveloperTest.Types;
using System.Collections.Generic;

namespace Smartwyre.DeveloperTest.Data;

public class RebateDataStore : IRebateDataStore
{
    private readonly Dictionary<string, Rebate> _rebates;

    public RebateDataStore()
    {
        _rebates = new Dictionary<string, Rebate>
        {
            {
                "REBATE-001",
                new Rebate
                {
                    Identifier = "REBATE-001",
                    Incentive = IncentiveType.FixedCashAmount,
                    Amount = 50m,
                    Percentage = 0m
                }
            },
            {
                "REBATE-002",
                new Rebate
                {
                    Identifier = "REBATE-002",
                    Incentive = IncentiveType.FixedRateRebate,
                    Amount = 0m,
                    Percentage = 0.15m
                }
            },
            {
                "REBATE-003",
                new Rebate
                {
                    Identifier = "REBATE-003",
                    Incentive = IncentiveType.AmountPerUom,
                    Amount = 10m,
                    Percentage = 0m
                }
            },
            {
                "REBATE-004",
                new Rebate
                {
                    Identifier = "REBATE-004",
                    Incentive = IncentiveType.FixedCashAmount,
                    Amount = 100m,
                    Percentage = 0m
                }
            },
            {
                "REBATE-005",
                new Rebate
                {
                    Identifier = "REBATE-005",
                    Incentive = IncentiveType.FixedRateRebate,
                    Amount = 0m,
                    Percentage = 0.20m
                }
            }
        };
    }

    public Rebate GetRebate(string rebateIdentifier)
    {
        if (string.IsNullOrWhiteSpace(rebateIdentifier))
        {
            return null;
        }

        return _rebates.TryGetValue(rebateIdentifier, out var rebate) ? rebate : null;
    }

    public void StoreCalculationResult(Rebate rebate, decimal rebateAmount)
    {
        // Update account in database, code removed for brevity
    }
}
