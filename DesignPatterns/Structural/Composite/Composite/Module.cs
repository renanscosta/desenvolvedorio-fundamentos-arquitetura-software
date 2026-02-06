using System;
using DesignPatterns.Structural.Composite.Componet;

namespace DesignPatterns.Structural.Composite.Composite;

public class Module : ICourseItem
{
    public string Title { get; }
    private readonly List<ICourseItem> _courseItems = new();

    public Module(string title)
    {
        Title = title;
    }

    public void AddCourseItem(ICourseItem courseItem)
    {
        _courseItems.Add(courseItem);
    }
    public void RemoveCourseItem(ICourseItem courseItem)
    {
        _courseItems.Remove(courseItem);
    }
    public void Display(int indentLevel)
    {
        Console.WriteLine(new string('-', indentLevel * 2) + Title);
        foreach (var item in _courseItems)
        {
            item.Display(indentLevel + 1); // RECURSÃO!
        }
    }

    public int GetTotalHours()
    {
        int totalHours = 0;
        foreach (var item in _courseItems)
        {
            totalHours += item.GetTotalHours(); // RECURSÃO!
        }
        return totalHours;
    }
}
