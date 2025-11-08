namespace Smartwyre.DeveloperTest.Types;

public class CalculateRebateResult
{
    public bool Success { get; set; }
    public decimal Amount { get; set; }

    public static CalculateRebateResult Failed()
    {
        return new CalculateRebateResult { Success = false, Amount = 0m };
    }

    public static CalculateRebateResult Succeeded(decimal amount)
    {
        return new CalculateRebateResult { Success = true, Amount = amount };
    }
}
