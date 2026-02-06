using System;
using DesignPatterns.Behavorial.Strategy.Strategy;

namespace DesignPatterns.Behavorial.Strategy.Context;

public class CheckoutService
{
    private IDiscountStrategy _discountStrategy;


    public CheckoutService(IDiscountStrategy discountStrategy)
    {
        _discountStrategy = discountStrategy;
    }

    public decimal CalculateFinalPrice(Course course)
    {
        return _discountStrategy.ApplyDiscount(course.BasePrice);
    }
}
