using System;

namespace Smartwyre.DeveloperTest.Types
{
    public interface IIncentiveTypeCalculatorFactory
    {
        IIncentiveTypeCalculator GetIncentiveCalculator(IncentiveType incentiveType);
        void Register(IncentiveType incentiveType, Func<IIncentiveTypeCalculator> constructor);
    }
}
