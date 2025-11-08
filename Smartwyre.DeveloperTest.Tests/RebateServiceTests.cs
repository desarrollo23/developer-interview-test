using Moq;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Types;
using System;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests;

public class RebateServiceTests
{
    private readonly Mock<IRebateDataStore> _rebateDataStoreMock;
    private readonly Mock<IProductDataStore> _productDataStoreMock;
    private readonly Mock<IIncentiveTypeCalculatorFactory> _calculatorFactoryMock;
    private readonly RebateService _rebateService;

    public RebateServiceTests()
    {
        _rebateDataStoreMock = new Mock<IRebateDataStore>();
        _productDataStoreMock = new Mock<IProductDataStore>();
        _calculatorFactoryMock = new Mock<IIncentiveTypeCalculatorFactory>();
        _rebateService = new RebateService(
            _rebateDataStoreMock.Object,
            _productDataStoreMock.Object,
            _calculatorFactoryMock.Object
        );
    }

    [Fact]
    public void Calculate_WhenRebateIsNull_ReturnsFailedResult()
    {
        // Arrange
        var request = new CalculateRebateRequest
        {
            RebateIdentifier = "REBATE-001",
            ProductIdentifier = "PROD-001",
            Volume = 10m
        };

        _rebateDataStoreMock.Setup(x => x.GetRebate(request.RebateIdentifier)).Returns((Rebate)null);

        // Act
        var result = _rebateService.Calculate(request);

        // Assert
        Assert.False(result.Success);
        Assert.Equal(0m, result.Amount);
        _rebateDataStoreMock.Verify(x => x.GetRebate(request.RebateIdentifier), Times.Once);
        _productDataStoreMock.Verify(x => x.GetProduct(It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public void Calculate_WhenCalculatorReturnsSuccess_StoresCalculationResult()
    {
        // Arrange
        var request = new CalculateRebateRequest
        {
            RebateIdentifier = "REBATE-001",
            ProductIdentifier = "PROD-001",
            Volume = 10m
        };

        var rebate = new Rebate
        {
            Identifier = "REBATE-001",
            Incentive = IncentiveType.FixedCashAmount,
            Amount = 100m
        };

        var product = new Product
        {
            Identifier = "PROD-001",
            Price = 50m,
            SupportedIncentives = SupportedIncentiveType.FixedCashAmount
        };

        var calculatorMock = new Mock<IIncentiveTypeCalculator>();
        var expectedResult = CalculateRebateResult.Succeeded(100m);

        _rebateDataStoreMock.Setup(x => x.GetRebate(request.RebateIdentifier)).Returns(rebate);
        _productDataStoreMock.Setup(x => x.GetProduct(request.ProductIdentifier)).Returns(product);
        _calculatorFactoryMock.Setup(x => x.GetIncentiveCalculator(rebate.Incentive)).Returns(calculatorMock.Object);
        calculatorMock.Setup(x => x.Calculate(rebate, product, request)).Returns(expectedResult);

        // Act
        var result = _rebateService.Calculate(request);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(100m, result.Amount);
        _rebateDataStoreMock.Verify(x => x.StoreCalculationResult(rebate, 100m), Times.Once);
    }

    [Fact]
    public void Calculate_WhenCalculatorReturnsFailure_DoesNotStoreCalculationResult()
    {
        // Arrange
        var request = new CalculateRebateRequest
        {
            RebateIdentifier = "REBATE-001",
            ProductIdentifier = "PROD-001",
            Volume = 10m
        };

        var rebate = new Rebate
        {
            Identifier = "REBATE-001",
            Incentive = IncentiveType.FixedCashAmount,
            Amount = 100m
        };

        var product = new Product
        {
            Identifier = "PROD-001",
            Price = 50m,
            SupportedIncentives = SupportedIncentiveType.FixedCashAmount
        };

        var calculatorMock = new Mock<IIncentiveTypeCalculator>();
        var failedResult = CalculateRebateResult.Failed();

        _rebateDataStoreMock.Setup(x => x.GetRebate(request.RebateIdentifier)).Returns(rebate);
        _productDataStoreMock.Setup(x => x.GetProduct(request.ProductIdentifier)).Returns(product);
        _calculatorFactoryMock.Setup(x => x.GetIncentiveCalculator(rebate.Incentive)).Returns(calculatorMock.Object);
        calculatorMock.Setup(x => x.Calculate(rebate, product, request)).Returns(failedResult);

        // Act
        var result = _rebateService.Calculate(request);

        // Assert
        Assert.False(result.Success);
        _rebateDataStoreMock.Verify(x => x.StoreCalculationResult(It.IsAny<Rebate>(), It.IsAny<decimal>()), Times.Never);
    }

    [Fact]
    public void Calculate_WhenCalculatorFactoryThrowsArgumentException_ReturnsFailedResult()
    {
        // Arrange
        var request = new CalculateRebateRequest
        {
            RebateIdentifier = "REBATE-001",
            ProductIdentifier = "PROD-001",
            Volume = 10m
        };

        var rebate = new Rebate
        {
            Identifier = "REBATE-001",
            Incentive = IncentiveType.FixedCashAmount,
            Amount = 100m
        };

        var product = new Product
        {
            Identifier = "PROD-001",
            Price = 50m,
            SupportedIncentives = SupportedIncentiveType.FixedCashAmount
        };

        _rebateDataStoreMock.Setup(x => x.GetRebate(request.RebateIdentifier)).Returns(rebate);
        _productDataStoreMock.Setup(x => x.GetProduct(request.ProductIdentifier)).Returns(product);
        _calculatorFactoryMock.Setup(x => x.GetIncentiveCalculator(rebate.Incentive))
            .Throws(new ArgumentException("Incentive Type no registered"));

        // Act
        var result = _rebateService.Calculate(request);

        // Assert
        Assert.False(result.Success);
        _rebateDataStoreMock.Verify(x => x.StoreCalculationResult(It.IsAny<Rebate>(), It.IsAny<decimal>()), Times.Never);
    }
}



