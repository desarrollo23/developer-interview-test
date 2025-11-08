using System;

namespace Smartwyre.DeveloperTest.Types
{
    public class AmountPerUom : IIncentiveTypeCalculator
    {
        public SupportedIncentiveType SupportedIncentiveType => SupportedIncentiveType.AmountPerUom;

        public CalculateRebateResult Calculate(Rebate rebate, Product product, CalculateRebateRequest request)
        {
            if(!IsAvailableToCalculate(rebate, product, request))
            {
                return CalculateRebateResult.Failed();
            }

            decimal resultAmount = 0m;
            resultAmount += rebate.Amount * request.Volume;

            return CalculateRebateResult.Succeeded(resultAmount);
        }

        public bool IsAvailableToCalculate(Rebate rebate, Product product, CalculateRebateRequest request)
        {
            return (rebate != null && product != null
                && product.SupportedIncentives.HasFlag(SupportedIncentiveType.AmountPerUom)
                && rebate.Amount > 0 || request.Volume > 0);
        }
    }
}
