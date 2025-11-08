using Smartwyre.DeveloperTest.Types;
using System.Collections.Generic;

namespace Smartwyre.DeveloperTest.Data;

public class ProductDataStore : IProductDataStore
{
    private readonly Dictionary<string, Product> _products;

    public ProductDataStore()
    {
        _products = new Dictionary<string, Product>
        {
            {
                "PROD-001",
                new Product
                {
                    Id = 1,
                    Identifier = "PROD-001",
                    Price = 100m,
                    Uom = "kg",
                    SupportedIncentives = SupportedIncentiveType.FixedCashAmount 
                }
            },
            {
                "PROD-002",
                new Product
                {
                    Id = 2,
                    Identifier = "PROD-002",
                    Price = 50m,
                    Uom = "liters",
                    SupportedIncentives = SupportedIncentiveType.FixedRateRebate
                }
            },
            {
                "PROD-003",
                new Product
                {
                    Id = 3,
                    Identifier = "PROD-003",
                    Price = 200m,
                    Uom = "units",
                    SupportedIncentives = SupportedIncentiveType.AmountPerUom
                }
            }
        };
    }

    public Product GetProduct(string productIdentifier)
    {
        if (string.IsNullOrWhiteSpace(productIdentifier))
        {
            return null;
        }

        return _products.TryGetValue(productIdentifier, out var product) ? product : null;
    }
}
