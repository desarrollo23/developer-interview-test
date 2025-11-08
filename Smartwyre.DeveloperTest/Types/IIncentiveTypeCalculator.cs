namespace Smartwyre.DeveloperTest.Types
{
    public interface IIncentiveTypeCalculator
    {
        SupportedIncentiveType SupportedIncentiveType { get; }
        CalculateRebateResult Calculate(Rebate rebate, Product product, CalculateRebateRequest request);
        public bool IsAvailableToCalculate(Rebate rebate, Product product, CalculateRebateRequest request);
    }
}
