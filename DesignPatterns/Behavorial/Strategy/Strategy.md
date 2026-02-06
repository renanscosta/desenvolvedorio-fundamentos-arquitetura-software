Vou montar um desafio bem prático em cima de um domínio que você já domina: LMS + pagamentos/descontos.

***

## 🎯 Objetivo do padrão

Aplicar o padrão **Strategy** para **variar o comportamento** de uma regra de negócio **sem if/switch gigante**, trocando o comportamento em runtime via composição.

***

## 📋 Implementação: Cálculo de Preço de Curso com Estratégias de Desconto

Este projeto implementa o padrão Strategy em um cenário de e-commerce de cursos online. Cada curso tem:

- Preço base (ex.: R$ 200)
- Pode ou não ter desconto, e o tipo de desconto pode variar dinamicamente.

**Estratégias de desconto implementadas:**

1. ✅ **Sem desconto** (preço cheio)  
2. ✅ **Desconto percentual** (ex.: cupom 10%)  
3. ✅ **Desconto fixo** (R$ 50 off)  
4. ✅ **Desconto por Black Friday** (30% até limite de R$ 200)  

**Benefício principal:**

> O serviço `CheckoutService` **não possui if/switch** para decidir qual desconto aplicar.  
> Ele recebe **uma estratégia de desconto** via injeção de dependência e só chama um método.

***

## Contratos e classes que você deve criar

### 1. Strategy – contrato comum

**Arquivo:** `Strategy/IDiscountStrategy.cs`

```csharp
public interface IDiscountStrategy
{
    decimal ApplyDiscount(decimal originalPrice);
}
```

### 2. Estratégias Implementadas

**Arquivo:** `ConcreteStrategy/Strategies.cs`

#### 1. Sem Desconto
```csharp
public class NoDiscountStrategy : IDiscountStrategy
{
    public decimal ApplyDiscount(decimal originalPrice)
    {
        return originalPrice;
    }
}
```

#### 2. Desconto Percentual (10%)
```csharp
public class PercentageDiscountStrategy : IDiscountStrategy
{
    private readonly decimal _percentage; // 0.10m = 10%

    public PercentageDiscountStrategy(decimal percentage)
    {
        _percentage = percentage;
    }

    public decimal ApplyDiscount(decimal originalPrice)
    {
        return originalPrice - (originalPrice * _percentage);
    }
}
```

#### 3. Desconto Fixo (R$ 50)
```csharp
public class FixedAmountDiscountStrategy : IDiscountStrategy
{
    private readonly decimal _amount;

    public FixedAmountDiscountStrategy(decimal amount)
    {
        _amount = amount;
    }

    public decimal ApplyDiscount(decimal originalPrice)
    {
        decimal discountedPrice = originalPrice - _amount;
        return discountedPrice < 0 ? 0 : discountedPrice;
    }
}
```

#### 4. Black Friday (30% até máximo de R$ 200)
```csharp
public class BlackFridayDiscountStrategy : IDiscountStrategy
{
    public decimal ApplyDiscount(decimal originalPrice)
    {
        decimal discount = originalPrice * 0.30m;
        if (discount > 200)
        {
            discount = 200;
        }
        return originalPrice - discount;
    }
}
```

***

### 3. Context – quem usa a Strategy

**Arquivo:** `Context/Course.cs`

```csharp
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
```

**Arquivo:** `Context/CheckoutService.cs`

```csharp
public class CheckoutService
{
    private IDiscountStrategy _discountStrategy;

    public CheckoutService(IDiscountStrategy discountStrategy)
    {
        _discountStrategy = discountStrategy;
    }

    public decimal CalculateFinalPrice(Course course)
    {
        // O serviço NÃO sabe qual é a estratégia concreta.
        // Ele só chama o método da Strategy.
        return _discountStrategy.ApplyDiscount(course.BasePrice);
    }
}
```

***

### 4. Executor – Integração com Dependency Injection

**Arquivo:** `ExecutorStrategy.cs`

O padrão foi integrado com o container de DI do .NET Core usando **Keyed Services**, permitindo registrar múltiplas implementações da interface e resolvê-las por chave:

```csharp
public class ExecutorStrategy
{
    public static void Execute()
    {
        using var scope = new ServiceCollection()
            .AddKeyedScoped<IDiscountStrategy, NoDiscountStrategy>("NoDiscount", 
                (provider, key) => new NoDiscountStrategy())
            .AddKeyedScoped<IDiscountStrategy, PercentageDiscountStrategy>("PercentageDiscount", 
                (provider, key) => new PercentageDiscountStrategy(0.10m))
            .AddKeyedScoped<IDiscountStrategy, FixedAmountDiscountStrategy>("FixedAmountDiscount", 
                (provider, key) => new FixedAmountDiscountStrategy(50m))
            .AddKeyedScoped<IDiscountStrategy, BlackFridayDiscountStrategy>("BlackFridayDiscount", 
                (provider, key) => new BlackFridayDiscountStrategy())
            .BuildServiceProvider();

        var course = new Course("Design Patterns", 200m);

        // Resolvendo cada estratégia por chave
        var noDiscountStrategy = scope.GetKeyedService<IDiscountStrategy>("NoDiscount");
        var percentageDiscountStrategy = scope.GetKeyedService<IDiscountStrategy>("PercentageDiscount");
        var fixedAmountDiscountStrategy = scope.GetKeyedService<IDiscountStrategy>("FixedAmountDiscount");
        var blackFridayDiscountStrategy = scope.GetKeyedService<IDiscountStrategy>("BlackFridayDiscount");

        // Utilizando cada estratégia
        var checkoutService = new CheckoutService(noDiscountStrategy);
        Console.WriteLine($"Preço final sem desconto: {checkoutService.CalculateFinalPrice(course):C}");

        checkoutService = new CheckoutService(percentageDiscountStrategy);
        Console.WriteLine($"Preço final com desconto percentual: {checkoutService.CalculateFinalPrice(course):C}");

        checkoutService = new CheckoutService(fixedAmountDiscountStrategy);
        Console.WriteLine($"Preço final com desconto fixo: {checkoutService.CalculateFinalPrice(course):C}");

        checkoutService = new CheckoutService(blackFridayDiscountStrategy);
        Console.WriteLine($"Preço final com desconto Black Friday: {checkoutService.CalculateFinalPrice(course):C}");
    }
}
```

**Saída esperada:**
```
Preço final sem desconto: R$ 200,00
Preço final com desconto percentual: R$ 180,00
Preço final com desconto fixo: R$ 150,00
Preço final com desconto Black Friday: R$ 140,00
```

***

## ✅ Características da implementação

### ✓ Sem if/switch em CheckoutService
O serviço não contém nenhuma lógica condicional. Ele recebe a estratégia no construtor e apenas a utiliza.

### ✓ Estratégias intercambiáveis
Cada tipo de desconto é uma classe separada que implementa `IDiscountStrategy`. É fácil trocar de uma para outra.

### ✓ Extensibilidade
Para adicionar um novo tipo de desconto (ex: "Desconto para VIP"), basta:
1. Criar uma nova classe que implemente `IDiscountStrategy`
2. Implementar o método `ApplyDiscount()`
3. Registrar no container de DI (em `ExecutorStrategy`)

**Nenhuma mudança necessária em `CheckoutService`.**

### ✓ Dependency Injection com Keyed Services
Utiliza `AddKeyedScoped<T>` do .NET Core para registrar múltiplas implementações com chaves únicas, permitindo resolvê-las em runtime sem ambiguidade.

***