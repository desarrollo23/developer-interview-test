# Smartwyre Developer Test Instructions

You have been selected to complete our candidate coding exercise. Please follow the directions in this readme.

Clone, **DO NOT FORK**, this repository to your account on the online Git resource of your choosing (GitHub, BitBucket, GitLab, etc.). Your solution should retain previous commit history and you should utilize best practices for committing your changes to the repository.

You are welcome to use whatever tools you normally would when coding — including documentation, libraries, frameworks, or AI tools (such as ChatGPT or Copilot).

However, it is important that you fully understand your solution. As part of the interview process, we will review your code with you in detail. You should be able to:

- Explain the design choices you made.
- Walk us through how your solution works.
- Make modifications or extensions to your code during the review.

Please note: if your submission appears to have been generated entirely by an AI agent or another third party, without your own understanding or contribution, it will not meet our evaluation criteria.

# The Exercise

In the 'RebateService.cs' file you will find a method for calculating a rebate. At a high level the steps for calculating a rebate are:

 1. Lookup the rebate that the request is being made against.
 2. Lookup the product that the request is being made against.
 2. Check that the rebate and request are valid to calculate the incentive type rebate.
 3. Store the rebate calculation.

What we'd like you to do is refactor the code with the following things in mind:

 - Adherence to SOLID principles
 - Testability
 - Readability
 - Currently there are 3 known incentive types. In the future the business will want to add many more incentive types. Your solution should make it easy for developers to add new incentive types in the future.

We’d also like you to 
 - Add some unit tests to the Smartwyre.DeveloperTest.Tests project to show how you would test the code that you’ve produced 
 - Run the RebateService from the Smartwyre.DeveloperTest.Runner console application accepting inputs (either via command line arguments or via prompts is fine)

The only specific "rules" are:

- The solution must build
- All tests must pass

You are free to use any frameworks/NuGet packages that you see fit. You should plan to spend around 1 hour completing the exercise.

Feel free to use code comments to describe your changes. You are also welcome to update this readme with any important details for us to consider.

Once you have completed the exercise either ensure your repository is available publicly or contact the hiring manager to set up a private share.

---

# Solution Overview

This document explains the architectural solution implemented to refactor the rebate calculation system, focusing on SOLID principles, testability, readability, and extensibility.

## Architecture Overview

The solution implements a **Strategy Pattern** combined with a **Factory Pattern** to create a flexible, extensible, and maintainable rebate calculation system. The architecture separates concerns and allows for easy addition of new incentive types without modifying existing code.

## Key Design Patterns

### 1. Strategy Pattern
Each incentive type (FixedCashAmount, FixedRateRebate, AmountPerUom) is implemented as a separate strategy class that implements the `IIncentiveTypeCalculator` interface. This allows each incentive type to have its own calculation logic while maintaining a consistent interface.

### 2. Factory Pattern
The `IncentiveTypeCalculatorFactory` uses a registry-based factory pattern to dynamically create calculator instances based on the incentive type. This decouples the creation logic from the service and makes it easy to register new incentive types.

### 3. Dependency Injection
All dependencies are injected through constructors, making the code testable and following the Dependency Inversion Principle (DIP).

## SOLID Principles Implementation

### Single Responsibility Principle (SRP)
- **RebateService**: Responsible only for orchestrating the rebate calculation process
- **IIncentiveTypeCalculator implementations**: Each calculator is responsible only for its specific incentive type calculation
- **IncentiveTypeCalculatorFactory**: Responsible only for creating calculator instances
- **Data Stores**: Responsible only for data access operations

### Open/Closed Principle (OCP)
The system is open for extension but closed for modification:
- To add a new incentive type, you only need to:
  1. Create a new class implementing `IIncentiveTypeCalculator`
  2. Register it in the factory (in `Program.cs`)
- No existing code needs to be modified

### Liskov Substitution Principle (LSP)
All calculator implementations can be used interchangeably through the `IIncentiveTypeCalculator` interface without breaking the application.

### Interface Segregation Principle (ISP)
Interfaces are focused and specific:
- `IIncentiveTypeCalculator`: Contains only methods relevant to incentive calculation
- `IRebateDataStore` and `IProductDataStore`: Separate interfaces for different data access concerns

### Dependency Inversion Principle (DIP)
- High-level modules (RebateService) depend on abstractions (interfaces), not concrete implementations
- All dependencies are injected, allowing for easy testing and swapping of implementations

## Component Structure

### Core Interfaces

#### `IIncentiveTypeCalculator`
```csharp
public interface IIncentiveTypeCalculator
{
    SupportedIncentiveType SupportedIncentiveType { get; }
    CalculateRebateResult Calculate(Rebate rebate, Product product, CalculateRebateRequest request);
    bool IsAvailableToCalculate(Rebate rebate, Product product, CalculateRebateRequest request);
}
```
This interface defines the contract that all incentive calculators must implement. Each calculator:
- Declares which incentive type it supports
- Implements the calculation logic
- Validates whether the calculation can be performed

#### `IIncentiveTypeCalculatorFactory`
```csharp
public interface IIncentiveTypeCalculatorFactory
{
    IIncentiveTypeCalculator GetIncentiveCalculator(IncentiveType incentiveType);
    void Register(IncentiveType incentiveType, Func<IIncentiveTypeCalculator> constructor);
}
```
The factory interface allows for:
- Registration of calculator types at runtime
- Retrieval of the appropriate calculator based on incentive type
- Lazy instantiation of calculators (using Func delegates)

### Calculator Implementations

Each incentive type has its own calculator class:

1. **FixedCashAmount**: Returns a fixed cash amount from the rebate
2. **FixedRateRebate**: Calculates rebate as `product.Price * rebate.Percentage * request.Volume`
3. **AmountPerUom**: Calculates rebate as `rebate.Amount * request.Volume`

Each calculator:
- Validates that the rebate, product, and request are valid for calculation
- Checks that the product supports the incentive type (using flags enum)
- Performs the specific calculation logic
- Returns a `CalculateRebateResult` with success status and amount

### Factory Implementation

The `IncentiveTypeCalculatorFactory` maintains a registry of calculator constructors:
- Uses a `Dictionary<IncentiveType, Func<IIncentiveTypeCalculator>>` to store constructors
- Allows registration of new calculators at runtime
- Creates new instances on each request (stateless design)
- Throws `ArgumentException` if an unregistered incentive type is requested

### Service Layer

The `RebateService` orchestrates the calculation process:
1. Retrieves the rebate and product from data stores
2. Validates that the rebate exists
3. Gets the appropriate calculator from the factory
4. Delegates calculation to the calculator
5. Stores the result if successful
6. Handles exceptions gracefully

### Data Access Layer

Both `ProductDataStore` and `RebateDataStore` implement in-memory data storage:
- **ProductDataStore**: Contains sample products with different supported incentive types
- **RebateDataStore**: Contains sample rebates with different incentive types
- Both implement their respective interfaces, making them easily replaceable with database implementations

## Extensibility

### Adding a New Incentive Type

To add a new incentive type (e.g., "PercentageDiscount"):

1. **Create the calculator class**:
```csharp
public class PercentageDiscount : IIncentiveTypeCalculator
{
    public SupportedIncentiveType SupportedIncentiveType => SupportedIncentiveType.PercentageDiscount;
    
    public CalculateRebateResult Calculate(Rebate rebate, Product product, CalculateRebateRequest request)
    {
        if (!IsAvailableToCalculate(rebate, product, request))
        {
            return CalculateRebateResult.Failed();
        }
        
        // Implementation logic here
        var resultAmount = /* calculation */;
        return CalculateRebateResult.Succeeded(resultAmount);
    }
    
    public bool IsAvailableToCalculate(Rebate rebate, Product product, CalculateRebateRequest request)
    {
        // Validation logic here
        return /* validation */;
    }
}
```

2. **Add to the enum** (if needed):
```csharp
public enum IncentiveType
{
    // ... existing types
    PercentageDiscount
}
```

3. **Register in Program.cs**:
```csharp
incentiveTypeCalculatorFactory.Register(IncentiveType.PercentageDiscount, () => new PercentageDiscount());
```

That's it! No other code needs to be modified.

## Testability

The solution is highly testable due to:
- **Dependency Injection**: All dependencies can be mocked
- **Interface-based design**: Easy to create test doubles
- **Separation of concerns**: Each component can be tested in isolation

### Unit Tests

Unit tests have been created for:
- `RebateService`: Tests the orchestration logic with mocked dependencies
- `IncentiveTypeCalculatorFactory`: Tests registration and retrieval
- Individual calculators: Tests calculation logic and validation

Tests use **xUnit** and **Moq** for mocking dependencies.

## Data Storage

The data stores (`ProductDataStore` and `RebateDataStore`) use in-memory dictionaries for demonstration purposes. In a production environment, these would be replaced with database implementations, but the interface-based design ensures no changes are needed in the service layer.

### Sample Data

**Products**:
- PROD-001: Supports FixedCashAmount
- PROD-002: Supports FixedRateRebate
- PROD-003: Supports AmountPerUom

**Rebates**:
- REBATE-001: FixedCashAmount with $50
- REBATE-002: FixedRateRebate with 15% percentage
- REBATE-003: AmountPerUom with $10 per unit
- REBATE-004: FixedCashAmount with $100
- REBATE-005: FixedRateRebate with 20% percentage

## Running the Application

The console application (`Smartwyre.DeveloperTest.Runner`) can be run in two ways:

1. **Command line arguments**:
   ```
   dotnet run -- <rebateIdentifier> <productIdentifier> <volume>
   ```

2. **Interactive mode** (if no arguments provided):
   - Prompts for rebate identifier
   - Prompts for product identifier
   - Prompts for volume

Example:
```
Rebate Identifier: REBATE-001
Product Identifier: PROD-001
Volume: 10
```

## Benefits of This Architecture

1. **Maintainability**: Clear separation of concerns makes code easy to understand and modify
2. **Extensibility**: New incentive types can be added without touching existing code
3. **Testability**: All components can be tested in isolation with mocked dependencies
4. **Flexibility**: Easy to swap implementations (e.g., replace in-memory stores with database stores)
5. **Readability**: Code is self-documenting with clear interfaces and single-purpose classes
6. **Type Safety**: Compile-time checking ensures correct usage of incentive types

## Future Enhancements

Potential improvements that could be made:
- Use a proper Dependency Injection container (e.g., Microsoft.Extensions.DependencyInjection)
- Add logging for calculation operations
- Implement caching for frequently accessed products/rebates
- Add validation attributes to request objects
- Implement async/await for data access operations
- Add comprehensive error handling and custom exceptions