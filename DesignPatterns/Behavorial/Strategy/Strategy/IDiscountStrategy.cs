using System;

namespace DesignPatterns.Behavorial.Strategy.Strategy;

public interface IDiscountStrategy
{
    decimal ApplyDiscount(decimal originalPrice);
}
