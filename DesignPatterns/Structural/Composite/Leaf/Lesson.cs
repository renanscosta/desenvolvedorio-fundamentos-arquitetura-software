using System;
using DesignPatterns.Structural.Composite.Componet;

namespace DesignPatterns.Structural.Composite.Leaf;

public class Lesson : ICourseItem
{
    public string Title { get; }
    private int DurationInMinutes { get; }

    public Lesson(string title, int durationInMinutes)
    {
        Title = title;
        DurationInMinutes = durationInMinutes;
    }

    public void Display(int indentLevel)
    {
        Console.WriteLine(new string('-', indentLevel * 2) + Title + $" - {DurationInMinutes} minutes");
    }

    public int GetTotalHours()
    {
        return DurationInMinutes;
    }
}
