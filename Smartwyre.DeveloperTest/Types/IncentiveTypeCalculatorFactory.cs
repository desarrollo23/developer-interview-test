using System.Collections.Generic;
using System;

namespace Smartwyre.DeveloperTest.Types
{
    public class IncentiveTypeCalculatorFactory: IIncentiveTypeCalculatorFactory
    {
        private readonly Dictionary<IncentiveType, Func<IIncentiveTypeCalculator>> registry = [];

        public void Register(IncentiveType incentiveType, Func<IIncentiveTypeCalculator> constructor)
        {
            registry[incentiveType] = constructor;
        }

        public IIncentiveTypeCalculator GetIncentiveCalculator(IncentiveType incentiveType)
        {
            if (registry.TryGetValue(incentiveType, out var constructor))
            {
                return constructor();
            }

            throw new ArgumentException("Incentive Type no registered");
        }
    }
}
