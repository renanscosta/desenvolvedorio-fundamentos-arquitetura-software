using System;

namespace DesignPatterns.Structural.Composite.Componet;

public interface ICourseItem
{
    string Title { get; }
    int GetTotalHours();
    void Display(int indentLevel);
}
