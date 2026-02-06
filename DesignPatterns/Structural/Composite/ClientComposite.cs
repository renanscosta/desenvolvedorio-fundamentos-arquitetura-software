using System;
using DesignPatterns.Structural.Composite.Composite;
using DesignPatterns.Structural.Composite.Leaf;

namespace DesignPatterns.Structural.Composite;

public class ClientComposite
{
    public static void Execute()
    {
        // Módulo: Conceitos Básicos
        var basics = new Module("Conceitos Básicos");
        basics.AddCourseItem(new Lesson("Entidades", 15));
        basics.AddCourseItem(new Lesson("Value Objects", 20));
        basics.AddCourseItem(new Lesson("Aggregates", 25));

        var subModuleBasics = new Module("Submódulo: SOLID");
        subModuleBasics.AddCourseItem(new Lesson("Single Responsibility Principle", 10));
        subModuleBasics.AddCourseItem(new Lesson("Open/Closed Principle", 12));
        subModuleBasics.AddCourseItem(new Lesson("Liskov Substitution Principle", 8));
        subModuleBasics.AddCourseItem(new Lesson("Interface Segregation Principle", 14));
        subModuleBasics.AddCourseItem(new Lesson("Dependency Inversion Principle", 11));
        basics.AddCourseItem(subModuleBasics);

        var course = new Module("OOP e Design Patterns em C#");
        course.AddCourseItem(basics);
        course.Display(0);
        Console.WriteLine($"Total Hours: {course.GetTotalHours()}");
    }
}
