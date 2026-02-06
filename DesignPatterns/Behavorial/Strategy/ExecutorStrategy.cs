using System;
using DesignPatterns.Behavorial.Strategy.Strategy;
using Microsoft.Extensions.DependencyInjection;

namespace DesignPatterns.Behavorial.Strategy;

public class ExecutorStrategy
{
    public static void Execute()
    {

        using var scope = new ServiceCollection()
            .AddKeyedScoped<IDiscountStrategy, ConcreteStrategy.NoDiscountStrategy>("NoDiscount", (provider, key) => new ConcreteStrategy.NoDiscountStrategy())
            .AddKeyedScoped<IDiscountStrategy, ConcreteStrategy.PercentageDiscountStrategy>("PercentageDiscount", (provider, key) => new ConcreteStrategy.PercentageDiscountStrategy(0.10m))
            .AddKeyedScoped<IDiscountStrategy, ConcreteStrategy.FixedAmountDiscountStrategy>("FixedAmountDiscount", (provider, key) => new ConcreteStrategy.FixedAmountDiscountStrategy(50m))
            .AddKeyedScoped<IDiscountStrategy, ConcreteStrategy.BlackFridayDiscountStrategy>("BlackFridayDiscount", (provider, key) => new ConcreteStrategy.BlackFridayDiscountStrategy())
            .BuildServiceProvider();


        var course = new Context.Course("Design Patterns", 200m);

        var noDiscountStrategy = scope.GetKeyedService<IDiscountStrategy>("NoDiscount");
        var percentageDiscountStrategy = scope.GetKeyedService<IDiscountStrategy>("PercentageDiscount");
        var fixedAmountDiscountStrategy = scope.GetKeyedService<IDiscountStrategy>("FixedAmountDiscount");
        var blackFridayDiscountStrategy = scope.GetKeyedService<IDiscountStrategy>("BlackFridayDiscount");

        var checkoutService = new Context.CheckoutService(noDiscountStrategy);
        Console.WriteLine($"Preço final sem desconto: {checkoutService.CalculateFinalPrice(course):C}");

        checkoutService = new Context.CheckoutService(percentageDiscountStrategy);
        Console.WriteLine($"Preço final com desconto percentual: {checkoutService.CalculateFinalPrice(course):C}");

        checkoutService = new Context.CheckoutService(fixedAmountDiscountStrategy);
        Console.WriteLine($"Preço final com desconto fixo: {checkoutService.CalculateFinalPrice(course):C}");

        checkoutService = new Context.CheckoutService(blackFridayDiscountStrategy);
        Console.WriteLine($"Preço final com desconto Black Friday: {checkoutService.CalculateFinalPrice(course):C}");
    }
}
