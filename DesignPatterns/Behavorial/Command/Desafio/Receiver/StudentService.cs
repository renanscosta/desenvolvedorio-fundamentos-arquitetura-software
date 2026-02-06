using System;

namespace DesignPatterns.Behavorial.Command.Desafio.Invoker;

public class StudentService
{
    private readonly List<string> _students = new() { "João", "Maria" };

    public void AddStudent(string name)
    {
        Console.WriteLine("Executando StudentService.AddStudent...");
        Console.WriteLine($"Adicionando aluno: {name}");
        _students.Add(name);
        Console.WriteLine($"Alunos totais: {_students.Count}");
    }

    public void RemoveStudent(string name)
    {
        Console.WriteLine($"Removendo aluno: {name}");
        _students.Remove(name);
        Console.WriteLine($"Alunos totais: {_students.Count}");
    }

    public List<string> GetStudents() => _students;
}
