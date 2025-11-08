using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Types;
using System;

namespace Smartwyre.DeveloperTest.Runner;

class Program
{
    static void Main(string[] args)
    {
        #region dependencies
        //set up dependency injection
        IIncentiveTypeCalculatorFactory incentiveTypeCalculatorFactory = new IncentiveTypeCalculatorFactory();
        incentiveTypeCalculatorFactory.Register(IncentiveType.FixedCashAmount, () => new FixedCashAmount());
        incentiveTypeCalculatorFactory.Register(IncentiveType.FixedRateRebate, () => new FixedRateRebate());
        incentiveTypeCalculatorFactory.Register(IncentiveType.AmountPerUom, () => new AmountPerUom());

        var rebateDataStore = new RebateDataStore();
        var productDataStore = new ProductDataStore();

        var rebateService = new RebateService(rebateDataStore, productDataStore, incentiveTypeCalculatorFactory);
        #endregion

        #region Logic section
        CalculateRebateRequest request;

        if (args.Length >= 3)
        {
            if (decimal.TryParse(args[2], out var volume))
            {
                request = new CalculateRebateRequest
                {
                    RebateIdentifier = args[0],
                    ProductIdentifier = args[1],
                    Volume = volume
                };
            }
            else
            {
                Console.WriteLine("Error: Volume must be a valid decimal number.");
                return;
            }
        }
        else
        {
            Console.WriteLine("Rebate Calculator");
            Console.WriteLine();

            Console.Write("Rebate Identifier: ");
            var rebateIdentifier = Console.ReadLine();

            Console.Write("Product Identifier: ");
            var productIdentifier = Console.ReadLine();

            Console.Write("Volume: ");
            var volumeInput = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(rebateIdentifier) ||
                string.IsNullOrWhiteSpace(productIdentifier) ||
                !decimal.TryParse(volumeInput, out var parsedVolume))
            {
                Console.WriteLine("Error: Invalid input. Please provide valid values.");
                return;
            }

            request = new CalculateRebateRequest
            {
                RebateIdentifier = rebateIdentifier,
                ProductIdentifier = productIdentifier,
                Volume = parsedVolume
            };
        }

        var result = rebateService.Calculate(request);

        if (result.Success)
        {
            Console.WriteLine($"Calculation successful. The rebate amount is {result.Amount}");
        }
        else
        {
            Console.WriteLine("Calculation failed. try again");
        }
        #endregion
    }
}
