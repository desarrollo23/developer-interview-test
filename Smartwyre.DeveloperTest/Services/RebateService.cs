using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Types;
using System;

namespace Smartwyre.DeveloperTest.Services;

public class RebateService : IRebateService
{
    private readonly IRebateDataStore _rebateDataStore;
    private readonly IProductDataStore _productDataStore;
    private readonly IIncentiveTypeCalculatorFactory _incentiveTypeCalculatorFactory;

    public RebateService(
        IRebateDataStore rebateDataStore,
        IProductDataStore productDataStore,
        IIncentiveTypeCalculatorFactory incentiveTypeCalculatorFactory)
    {
        _rebateDataStore = rebateDataStore;
        _productDataStore = productDataStore;
        _incentiveTypeCalculatorFactory = incentiveTypeCalculatorFactory;
    }

    public CalculateRebateResult Calculate(CalculateRebateRequest request)
    {
        Rebate rebate = _rebateDataStore.GetRebate(request.RebateIdentifier);
        Product product = _productDataStore.GetProduct(request.ProductIdentifier);
        CalculateRebateResult result = new CalculateRebateResult();

        if (rebate == null)
        {
            return CalculateRebateResult.Failed();
        }

        try
        {
            var calculator = _incentiveTypeCalculatorFactory.GetIncentiveCalculator(rebate.Incentive);

            result = calculator.Calculate(rebate, product, request);

            if(result.Success)
            {
                _rebateDataStore.StoreCalculationResult(rebate, result.Amount);
            }
        }
        catch (ArgumentException)
        {
            result.Success = false;
        }

        return result;
    }
}
