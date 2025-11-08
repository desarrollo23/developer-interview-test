using System;

namespace Smartwyre.DeveloperTest.Types;

[Flags]
public enum SupportedIncentiveType
{
    FixedRateRebate = 1 << 0,    // 1
    AmountPerUom = 1 << 1,       // 2
    FixedCashAmount = 1 << 2,    // 4
}
