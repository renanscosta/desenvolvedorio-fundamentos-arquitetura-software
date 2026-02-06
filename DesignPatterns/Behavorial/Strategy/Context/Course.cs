using System;

namespace DesignPatterns.Behavorial.Strategy.Context;

public class Course
{
    public string Title { get; }
    public decimal BasePrice { get; }

    public Course(string title, decimal basePrice)
    {
        Title = title;
        BasePrice = basePrice;
    }
}
