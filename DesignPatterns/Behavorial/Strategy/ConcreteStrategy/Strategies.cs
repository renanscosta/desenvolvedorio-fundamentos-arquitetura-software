using System;
using DesignPatterns.Behavorial.Strategy.Strategy;

namespace DesignPatterns.Behavorial.Strategy.ConcreteStrategy;

// 1. Sem desconto
public class NoDiscountStrategy : IDiscountStrategy
{
    public decimal ApplyDiscount(decimal originalPrice)
    {
        return originalPrice;
    }
}

// 2. Desconto percentual (ex.: 10%)
public class PercentageDiscountStrategy : IDiscountStrategy
{
    private readonly decimal _percentage; // 0.10m = 10%

    public PercentageDiscountStrategy(decimal percentage)
    {
        _percentage = percentage;
    }

    public decimal ApplyDiscount(decimal originalPrice)
    {
        return originalPrice - (originalPrice * _percentage);
    }
}

// 3. Desconto fixo (ex.: R$ 50)
public class FixedAmountDiscountStrategy : IDiscountStrategy
{
    private readonly decimal _amount;

    public FixedAmountDiscountStrategy(decimal amount)
    {
        _amount = amount;
    }

    public decimal ApplyDiscount(decimal originalPrice)
    {
        decimal discountedPrice = originalPrice - _amount;
        return discountedPrice < 0 ? 0 : discountedPrice;
    }
}

public class BlackFridayDiscountStrategy : IDiscountStrategy
{
    public decimal ApplyDiscount(decimal originalPrice)
    {
        decimal discount = originalPrice * 0.30m;
        if (discount > 200)
        {
            discount = 200;
        }
        return originalPrice - discount;
    }
}

