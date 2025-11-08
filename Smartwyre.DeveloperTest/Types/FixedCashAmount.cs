namespace Smartwyre.DeveloperTest.Types
{
    public class FixedCashAmount : IIncentiveTypeCalculator
    {
        public SupportedIncentiveType SupportedIncentiveType => SupportedIncentiveType.FixedCashAmount;

        public CalculateRebateResult Calculate(Rebate rebate, Product product, CalculateRebateRequest request)
        {
            if (!IsAvailableToCalculate(rebate, product, request))
            {
                return CalculateRebateResult.Failed();
            }

            var resultAmount = rebate.Amount;
            return CalculateRebateResult.Succeeded(resultAmount);
        }

        public bool IsAvailableToCalculate(Rebate rebate, Product product, CalculateRebateRequest request)
        {
            return rebate != null
                && product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedCashAmount)
                && rebate.Amount > 0;
        }
    }
}
