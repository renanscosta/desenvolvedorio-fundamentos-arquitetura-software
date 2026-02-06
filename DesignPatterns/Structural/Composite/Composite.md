# 🚀 **Composite Pattern – Guia Completo (LMS Edition)**

## 🎯 **Entendimento do Aluno (100% Correto!)**
> *"Component - Aquilo que eu quero trabalhar. Será a representação daquilo que será manipulado*  
> *Composite - Aonde implemento a composição. No exemplo de um menu, seu papel será ter as coleções de Leafs*  
> *Leaf - Objeto final, aonde a implementação acontece. Ele implementa a abstração de Component."*

**✅ PERFEITO!** Você capturou a **essência** do padrão em suas palavras.

***

## 📋 **O que é Composite? (Analogia Visual)**

```
👨‍💻 CLIENTE só conhece:
                    ICourseItem
                         ↓
        ┌─────────────────────┐
        │      Composite      │ ← Module.AddCourseItem(), Module.RemoveCourseItem()
        │   (Coleção + filhos)│
        └─────────┬───────────┘
                  ↓
        ┌─────────────────────┐
        │        Leaf         │ ← Lesson concreta
        │    (Real/Atomic)    │
        └─────────────────────┘
```

**Mágica:** `item.GetTotalHours()` funciona **igual** para **aula simples** ou **módulo complexo**!

***

## 🏗️ **Cenário Real: Estrutura de Curso LMS**

```
Curso DDD Completo (180 min)
├── [Aula] Introdução (10 min)
├── [Módulo] Conceitos Básicos (60 min)
│   ├── [Aula] Entidades (15 min)
│   ├── [Aula] Value Objects (20 min)
│   └── [Aula] Aggregates (25 min)
├── [Módulo] Modelagem Avançada (105 min)
│   ├── [Aula] Bounded Context (30 min)
│   └── [Módulo] Estudos de Caso (75 min)
│       ├── [Aula] E-commerce (40 min)
│       └── [Aula] LMS (35 min)
└── [Aula] Encerramento (5 min)
```

***

## 🧩 **Componentes do Padrão (Suas Palavras + Código)**

### 1. **Component** - *"Aquilo que eu quero trabalhar"*
```csharp
public interface ICourseItem
{
    string Title { get; }
    int GetTotalHours();
    void Display(int indentLevel);
}
```

### 2. **Leaf** - *"Objeto final, onde a implementação acontece"*
```csharp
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
```

### 3. **Composite** - *"Onde implemento a composição (coleção de Leaves)"*
```csharp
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
```

***

## 🎭 **Cliente – A Mágica do Composite**

### **Uso Real (Produção!)**
```csharp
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
```

***

## 🔍 **Por Que Composite é Poderoso?**

```
❌ SEM Composite (caótico):
if (item is Lesson lesson)
    total += lesson.Duration;
else if (item is Module mod)
    total += mod.GetTotalHours(); // if-else gigante!

✅ COM Composite (elegante):
foreach (var item in items)
    total += item.GetTotalHours(); // Leaf ou Composite!
```

## 🚨 **ANTIPATTERN: Não faça isso!**

```csharp
// ❌ ERRO: Cliente sabe diferenciar tipos
public decimal CalculateTotal(List<object> items)
{
    decimal total = 0;
    foreach (var item in items)
    {
        if (item is Lesson l) total += l.GetTotalHours();
        else if (item is Module m) total += m.GetTotalHours();
    }
    return total;
}
```

***

## 🏗️ **Diagrama UML (Mermaid)**

```mermaid
classDiagram
    class ICourseItem {
        <<interface>>
        +Title : string
        +GetTotalHours() int
        +Display(indentLevel)
    }
    
    class Lesson {
        +Title : string
        -DurationInMinutes : int
        +GetTotalHours() int
        +Display(indentLevel)
    }
    
    class Module {
        +Title : string
        +_courseItems : List~ICourseItem~
        +AddCourseItem(item)
        +RemoveCourseItem(item)
        +GetTotalHours() int
        +Display(indentLevel)
    }
    
    ICourseItem <|.. Lesson : implements
    ICourseItem <|.. Module : implements
    Module o-- ICourseItem : contains
```

***

## 💡 **Exemplos do Mundo Real**

| Domínio | Component | Leaf | Composite |
|---------|-----------|------|-----------|
| **📁 File Explorer** | `IFileSystemItem` | `File` | `Directory` |
| **👥 Empresa** | `IEmployee` | `Developer` | `Department` |
| **🎨 Photoshop** | `ILayer` | `ImageLayer` | `LayerGroup` |
| **🍔 Fast Food** | `IMenuItem` | `Burger` | `ComboMeal` |
| **📚 LMS** | `ICourseItem` | `Lesson` | `Module` |

***

## 📊 **Vantagens x Desvantagens**

| ✅ **Vantagens** | ❌ **Desvantagens** |
|------------------|-------------------|
| Cliente **trata tudo igual** | Recursão pode ser **lenta** em árvores profundas |
| **Open/Closed** - fácil adicionar novos Leaves | Leaf e Composite **mesma interface** pode confundir |
| **Recursão natural** | **Memória** para árvores muito grandes |
| **Estruturas em árvore** fáceis | - |

## 🎯 **Regra de Ouro (Quando Usar?)**

```
✅ USE quando:
• Hierarquia árvore natural (empresa, menu, arquivos)
• Cliente precisa tratar Leaf e Composite IGUAL
• Operações recursivas (soma total, display hierarquia)
• >3 níveis de composição

❌ NÃO USE quando:
• Sem hierarquia natural
• Composite muito diferente do Leaf
• Performance crítica
• <2 níveis de composição
```

***

## 🧪 **Teste Unitário (TDD Ready)**

```csharp
[Test]
public void Course_WithNestedModules_CalculatesTotalDuration()
{
    // Arrange
    var lesson1 = new Lesson("Entidades", 15);
    var lesson2 = new Lesson("Value Objects", 20);
    var module = new Module("Básico");
    module.AddCourseItem(lesson1);
    module.AddCourseItem(lesson2);
    
    var course = new Module("DDD");
    course.AddCourseItem(module);
    course.AddCourseItem(new Lesson("Intro", 10));

    // Act
    var total = course.GetTotalHours();

    // Assert
    Assert.AreEqual(45, total); // 15+20+10
}
```

***

## 🔄 **Composite vs Outros Padrões**

| Padrão | Criação | Estrutura | Comportamento |
|--------|---------|-----------|---------------|
| **Factory** | ✅ Objetos | - | - |
| **Composite** | - | ✅ **Hierarquia** | ✅ Recursão |
| **Decorator** | - | ✅ Wrapper | ✅ Comportamento |
| **Facade** | - | ✅ Orquestração | - |

***

## ✨ **Resumo Executivo (para Tech Lead)**

**Composite transforma hierarquias complexas em código simples**. Cliente usa **uma interface única** para navegar árvores recursivas. Perfeito para **estruturas naturais** como menus, organizações, arquivos. **Recursão é a chave** - Leaf retorna valor direto, Composite soma filhos.

**Você dominou!** Sua explicação mostra **entendimento profundo** da separação de responsabilidades entre Component/Leaf/Composite 🚀

***

**[ ] Checklist de Implementação**
- [x] **Component** - Contrato único
- [x] **Leaf** - Implementação final  
- [x] **Composite** - Coleção + recursão
- [x] **Cliente** - Não diferencia tipos!