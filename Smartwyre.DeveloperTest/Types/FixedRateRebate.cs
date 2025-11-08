namespace Smartwyre.DeveloperTest.Types
{
    public class FixedRateRebate : IIncentiveTypeCalculator
    {
        public SupportedIncentiveType SupportedIncentiveType => SupportedIncentiveType.FixedRateRebate;

        public CalculateRebateResult Calculate(Rebate rebate, Product product, CalculateRebateRequest request)
        {
            if (!IsAvailableToCalculate(rebate, product, request))
            {
                return CalculateRebateResult.Failed();
            }

            decimal resultAmount = 0m;
            resultAmount += product.Price * rebate.Percentage * request.Volume;

            return CalculateRebateResult.Succeeded(resultAmount);
        }

        public bool IsAvailableToCalculate(Rebate rebate, Product product, CalculateRebateRequest request)
        {
            return (rebate != null && product != null
                && product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedRateRebate)
                && rebate.Percentage > 0 || product.Price > 0 || request.Volume > 0);
        }
    }
}
