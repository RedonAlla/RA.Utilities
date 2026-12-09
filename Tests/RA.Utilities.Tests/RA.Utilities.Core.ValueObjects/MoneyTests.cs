using System;
using FluentAssertions;
using RA.Utilities.Core.Constants;
using RA.Utilities.Core.Exceptions;
using RA.Utilities.Core.ValueObjects;

namespace RA.Utilities.Tests.RA.Utilities.Core.ValueObjects;

/// <summary>
/// Contains unit tests for the <see cref="Money"/> value object.
/// </summary>
public class MoneyTests
{
    [Fact]
    public void Constructor_ShouldStoreAmountAndCurrency()
    {
        // Arrange
        var currency = new Currency("eur");

        // Act
        var money = new Money(12.5m, currency);

        // Assert
        money.Amount.Should().Be(12.5m);
        money.Currency.Should().Be(currency);
        money.Should().Be(new Money(12.5m, new Currency("EUR")));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(12.5)]
    public void PositiveMoney_WithNonNegativeAmount_ShouldCreateMoney(decimal amount)
    {
        // Arrange
        var currency = new Currency("EUR");

        // Act
        var money = Money.PositiveMoney(amount, currency);

        // Assert
        money.Amount.Should().Be(amount);
        money.Currency.Should().Be(currency);
    }

    [Fact]
    public void PositiveMoney_WithNegativeAmount_ShouldThrowPositiveMoneyError()
    {
        // Act
        Func<Money> act = () => Money.PositiveMoney(-1m, new Currency("EUR"));

        // Assert
        BadRequestException exception = act.Should().Throw<BadRequestException>().Which;
        exception.ErrorCode.Should().Be(BaseResponseCode.BadRequest);
        exception.Errors.Should().ContainSingle();
        exception.Errors[0].ErrorCode.Should().Be(BaseErrorCode.PositiveMoney);
        exception.Errors[0].ErrorMessage.Should().Be(BaseErrorMessage.PositiveMoney);
        exception.Errors[0].PropertyName.Should().Be("Amount");
        exception.Errors[0].AttemptedValue.Should().Be(-1m);
    }

    [Fact]
    public void Add_SameCurrency_ShouldReturnSum()
    {
        // Arrange
        var left = new Money(10m, new Currency("EUR"));
        var right = new Money(2.5m, new Currency("eur"));

        // Act
        Money sum = left.Add(right);

        // Assert
        sum.Amount.Should().Be(12.5m);
        sum.Currency.Should().Be(new Currency("EUR"));
    }

    [Fact]
    public void Add_DifferentCurrency_ShouldThrowCurrencyMismatchError()
    {
        // Arrange
        var left = new Money(10m, new Currency("EUR"));
        var right = new Money(2.5m, new Currency("USD"));

        // Act
        Func<Money> act = () => left.Add(right);

        // Assert
        BadRequestException exception = act.Should().Throw<BadRequestException>().Which;
        exception.ErrorCode.Should().Be(BaseResponseCode.BadRequest);
        exception.Errors.Should().ContainSingle();
        exception.Errors[0].ErrorCode.Should().Be(BaseErrorCode.CurrencyMismatch);
        exception.Errors[0].ErrorMessage.Should().Be(BaseErrorMessage.CurrencyMismatch);
        exception.Errors[0].PropertyName.Should().Be("Currency");
        exception.Errors[0].AttemptedValue.Should().Be(right.Currency);
        exception.Errors[0].ExpectedValue.Should().Be(left.Currency);
    }

    [Fact]
    public void Subtract_SameCurrency_ShouldReturnDifference()
    {
        // Arrange
        var left = new Money(10m, new Currency("EUR"));
        var right = new Money(2.5m, new Currency("eur"));

        // Act
        Money difference = left.Subtract(right);

        // Assert
        difference.Amount.Should().Be(7.5m);
        difference.Currency.Should().Be(new Currency("EUR"));
    }

    [Fact]
    public void Subtract_DifferentCurrency_ShouldThrowCurrencyMismatchError()
    {
        // Arrange
        var left = new Money(10m, new Currency("EUR"));
        var right = new Money(2.5m, new Currency("USD"));

        // Act
        Func<Money> act = () => left.Subtract(right);

        // Assert
        BadRequestException exception = act.Should().Throw<BadRequestException>().Which;
        exception.Errors.Should().ContainSingle();
        exception.Errors[0].ErrorCode.Should().Be(BaseErrorCode.CurrencyMismatch);
        exception.Errors[0].ErrorMessage.Should().Be(BaseErrorMessage.CurrencyMismatch);
        exception.Errors[0].PropertyName.Should().Be("Currency");
        exception.Errors[0].AttemptedValue.Should().Be(right.Currency);
        exception.Errors[0].ExpectedValue.Should().Be(left.Currency);
    }

    [Fact]
    public void ToString_ShouldFormatAmountAndCurrency()
    {
        // Act
        string text = new Money(12.5m, new Currency("usd")).ToString();

        // Assert
        text.Should().StartWith("12.5 ").And.Contain("USD");
    }
}
