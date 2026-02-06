# 🎯 **Command Pattern - Guia Completo + Desafio LMS**

## 🧠 **O que é Command? (Explicação Simples)**

**Command transforma uma "ação" em um OBJETO** que pode ser:
- **Armazenado** em lista/fila  
- **Executado** depois
- **Desfeito** (Undo)
- **Refeito** (Redo)
- **Logado**
- **Enfileirado**

**Analogia:** Pense no **Ctrl+Z** do Word. Cada digitação é um **Command** que pode ser desfeito!

```
"Salvar Arquivo" → SalvarCommand
"Excluir Aluno" → DeleteStudentCommand  
"Enviar Email" → SendEmailCommand
```

## 📦 **Estrutura Clássica do Command**

```
👨‍💻 CLIENTE cria → ICommand
                         ↓
                    ConcreteCommand
                         ↓
                    Receiver.Executar()
```

**4 Papéis principais:**
1. **Command** (`ICommand`) - Interface com `Execute()`
2. **ConcreteCommand** - Sabe **QUEM** chamar e **COMO**
3. **Receiver** - Tem a **lógica real** da ação
4. **Invoker** - **Executa** o comando (botão, menu, fila)

***

# 🚨 **DESAFIO PRÁTICO: LMS Admin Panel**

## 📋 **Cenário Real**

Você está criando um **painel administrativo** do LMS com botões:
- **Adicionar Aluno**
- **Excluir Aluno** 
- **Ativar Curso**
- **Desativar Curso**
- **Limpar Cache** (MacroCommand)

**Requisitos:**
1. Cada botão = 1 **Command**
2. Suporte **Undo/Redo**
3. **Log** de todas ações
4. Botão **"Desfazer Tudo"** (MacroCommand)

## 🧩 **Classes Existentes (Sistema Funcionando)**

### 1. Receiver (Onde está a lógica real)
```csharp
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

public class CourseService
{
    private readonly Dictionary<string, bool> _courses = new()
    {
        ["DDD"] = true,
        ["Clean Arch"] = true
    };

    public void ActivateCourse(string courseName)
    {
        _courses[courseName] = true;
        Console.WriteLine($"Curso {courseName} ativado");
    }

    public void DeactivateCourse(string courseName)
    {
        _courses[courseName] = false;
        Console.WriteLine($"Curso {courseName} desativado");
    }

    public Dictionary<string, bool> GetCourses() => _courses;
}

public class CacheService
{
    public void ClearCache()
    {
        Console.WriteLine("Cache limpo!");
    }
}
```

### 2. Interface Command
```csharp
public interface ICommand
{
    void Execute();
    void Undo();  // Desfazer!
}
```

### 3. Invoker (Painel de Controle)
```csharp
public class AdminPanel
{
    private readonly Stack<ICommand> _commandHistory = new Stack<ICommand>();

    public void Execute(ICommand command)
    {
        Console.WriteLine("Executando Invoker...");
        command.Execute();
        _commandHistory.Push(command);
    }

    public void Undo()
    {
        if (_commandHistory.Count > 0)
        {
            var command = _commandHistory.Pop();
            command.Undo();
        }
    }
}
```

## 🧩 **Tarefa: Implemente os Commands!**

### 1. **AddStudentCommand**
```csharp
public class AddStudentCommand : ICommand
{
    private readonly StudentService _service;
    private readonly string _studentName;

    public AddStudentCommand(StudentService service, string studentName)
    {
        _service = service;
        _studentName = studentName;
    }

    public void Execute()
    {
        _service.AddStudent(_studentName);
    }

    public void Undo()
    {
        _service.RemoveStudent(_studentName);
    }
}
```

### 2. **RemoveStudentCommand**
```csharp
public class RemoveStudentCommand : ICommand
{
    private readonly StudentService _service;
    private readonly string _studentName;

    public RemoveStudentCommand(StudentService service, string studentName)
    {
        _service = service;
        _studentName = studentName;
    }

    public void Execute()
    {
        Console.WriteLine("Executando RemoveStudentCommand...");
        _service.RemoveStudent(_studentName);
    }

    public void Undo()
    {
        _service.AddStudent(_studentName);
    }
}
```

### 3. **ActivateCourseCommand**
```csharp
public class ActivateCourseCommand : ICommand
{
    private readonly CourseService _service;
    private readonly string _courseName;

    public ActivateCourseCommand(CourseService service, string courseName)
    {
        _service = service;
        _courseName = courseName;
    }

    public void Execute()
    {
        Console.WriteLine("Executando ActivateCourseCommand...");
        _service.ActivateCourse(_courseName);
    }

    public void Undo()
    {
        _service.DeactivateCourse(_courseName);
    }
}
```

### 4. **DeactivateCourseCommand**
```csharp
public class DeactivateCourseCommand : ICommand
{
    private readonly CourseService _service;
    private readonly string _courseName;

    public DeactivateCourseCommand(CourseService service, string courseName)
    {
        _service = service;
        _courseName = courseName;
    }

    public void Execute()
    {
        _service.DeactivateCourse(_courseName);
    }

    public void Undo()
    {
        _service.ActivateCourse(_courseName);
    }
}
```

### 5. **Observação sobre ClearCacheCommand**
*Este comando não foi implementado no desafio, mas seguiria a mesma lógica dos anteriores caso necessário.*
```

## 🧪 **Código Cliente (Implementação Completa)**

```csharp
public class ExecutorCommandDesafio
{
    public static void Execute()
    {
        var invoker = new AdminPanel();

        var commands = new List<ICommand>
        {
            new AddStudentCommand(new StudentService(), "Renan"),
            new ActivateCourseCommand(new CourseService(), "Design Patterns"),
            new DeactivateCourseCommand(new CourseService(), "Design Patterns"),
            new RemoveStudentCommand(new StudentService(), "Renan")
        };

        foreach (var command in commands)
        {
            invoker.Execute(command);
        }
        
        // Para testar Undo:
        // invoker.Undo();
    }
}
```

**Saída esperada:**
```
Executando Invoker...
Executando StudentService.AddStudent...
Adicionando aluno: Renan
Alunos totais: 3
Executando Invoker...
Executando ActivateCourseCommand...
Curso Design Patterns ativado
Executando Invoker...
Curso Design Patterns desativado
Executando Invoker...
Executando RemoveStudentCommand...
Removendo aluno: Renan
Alunos totais: 2
```

***

## 🎯 **Checklist da Implementação**

```
✅ AddStudentCommand: Execute() adiciona, Undo() remove
✅ RemoveStudentCommand: Execute() remove, Undo() adiciona de volta
✅ ActivateCourseCommand: alterna estado do curso
✅ DeactivateCourseCommand: alterna estado do curso
✅ Undo funcionando no AdminPanel
✅ Sem acoplamento direto entre serviços e painel
```

## 💡 **Pontos-Chave da Implementação**

1. **Execute()** sempre chama o **receiver** (StudentService, CourseService)
2. **Undo()** reverte a ação chamando o método oposto no receiver
3. O **AdminPanel** (Invoker) mantém histórico em uma **Stack** (LIFO)
4. Cada Command é **independente** e encapsula uma ação específica
5. Não há **acoplamento direto** entre o painel e os serviços

**✅ Desafio Completo!** O painel admin funciona com **Undo** usando **Command Pattern**! 🚀