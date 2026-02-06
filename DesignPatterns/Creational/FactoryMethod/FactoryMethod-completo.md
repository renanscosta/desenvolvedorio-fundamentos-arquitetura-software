# Factory Method – Guia Completo para Iniciantes

## Objetivo do padrão

Factory Method delega a subclasses a criação de objetos, garantindo que clientes trabalhem com abstrações e permitam introduzir novos produtos sem alterar o código que os usa. 

**Simplicidade:** Enquanto Abstract Factory cria **famílias de objetos** (ex: processador + recibo PIX), Factory Method cria **um único objeto variável** (ex: qual relatório gerar).

---

## Componentes Principais

### 1. **Creator (Criador)**
A classe abstrata que define o **Factory Method** e o algoritmo que o usa (Template Method).

```csharp
public abstract class ReportGenerator
{
    public abstract IReport CreateReport();

    public void GenerateReportAsync()
    {
        var report = CreateReport(); // <- Factory Method chamado aqui!

        Console.WriteLine($"Gerando relatório {report.FileExtension}...");
        report.Generate();
    }
}
```

## Dois Cenários Reais do Seu Documento

### Cenário 1: BancoDeDados (`DbFactory`) - com Helper Estático

```csharp
// Creator Abstrato
public abstract class DbFactory
{
    public abstract DbConnector CreateConnector(string connectionString);

    public static DbFactory GetFactory(Database database)
    {
        return database switch
        {
            Database.SqlServer => new SqlServerFactory(),
            Database.Oracle => new OracleFactory(),
            _ => throw new NotSupportedException("Database not supported")
        };
    }
}

public enum Database
{
    SqlServer,
    Oracle
}

// Product Abstrato
public abstract class DbConnector
{
    protected string ConnectionString { get; set; }

    protected DbConnector(string connectionString)
    {
        ConnectionString = connectionString;
    }

    public abstract Connection Connect();
}

// Products Concretos
public class SqlServerConector : DbConnector
{
    public SqlServerConector(string connectionString) : base(connectionString)
    {
    }

    public override Connection Connect()
    {
        var connection = new Connection(ConnectionString);
        connection.Open();
        return connection;
    }
}

public class OracleConnector : DbConnector
{
    public OracleConnector(string connectionString) : base(connectionString)
    {
    }

    public override Connection Connect()
    {
        var connection = new Connection(ConnectionString);
        connection.Open();
        return connection;
    }
}

// Factories Concretas
public class SqlServerFactory : DbFactory
{
    public override DbConnector CreateConnector(string connectionString)
    {
        return new SqlServerConector(connectionString);
    }
}

public class OracleFactory : DbFactory
{
    public override DbConnector CreateConnector(string connectionString)
    {
        return new OracleConnector(connectionString);
    }
}

// Cliente
public class ExecutorFactoryMethodBD
{
    public static void Execute()
    {
        var sqlcnn = DbFactory.GetFactory(Database.SqlServer)
            .CreateConnector("Server=localhost;Database=MinhaBase;User Id=meuUsuario;Password=minhaSenha;")
            .Connect();

        sqlcnn.ExecuteCommand("SELECT * FROM TabelaSqlServer");
        sqlcnn.Close();

        var oracleCnn = DbFactory.GetFactory(Database.Oracle)
            .CreateConnector("Data Source=meuOracleDB;User Id=meuUsuario;Password=minhaSenha;")
            .Connect();

        oracleCnn.ExecuteCommand("SELECT * FROM TabelaOracle");
        oracleCnn.Close();
    }
}
```

**Quando usar:** Decisão centralizada, configuração fixa na startup.

---

### Cenário 2: Relatórios (`ReportGenerator`) - Polimorfismo Puro

Ver exemplos de `PdfGenerator`, `ExcelGenerator` e `HtmlGenerator` acima.

**Quando usar:** Extensibilidade, múltiplas implementações, DI/IoC.

---

## Diagramas de Classe

### Banco de Dados (`DbFactory`)

```mermaid
classDiagram
    class DbFactory {
        <<abstract>>
        +CreateConnector(connectionString) DbConnector
        +GetFactory(database) DbFactory
    }
    class SqlServerFactory
    class OracleFactory
    class DbConnector {
        <<abstract>>
        #ConnectionString : string
        +Connect() Connection
    }
    class SqlServerConector {
        +Connect() Connection
    }
    class OracleConnector {
        +Connect() Connection
    }
    class Connection {
        +Open()
        +ExecuteCommand(sql)
        +Close()
    }

    DbFactory <|-- SqlServerFactory
    DbFactory <|-- OracleFactory
    DbConnector <|-- SqlServerConector
    DbConnector <|-- OracleConnector
    SqlServerFactory --> SqlServerConector
    OracleFactory --> OracleConnector
    SqlServerConector --> Connection
    OracleConnector --> Connection
```

### Relatórios (`ReportGenerator`)

```mermaid
classDiagram
    class ReportGenerator {
        <<abstract>>
        +CreateReport() IReport
        +GenerateReportAsync()
    }
    class PdfGenerator
    class ExcelGenerator
    class HtmlGenerator
    class IReport {
        <<interface>>
        +FileExtension : string
        +Generate()
    }
    class PdfReport
    class ExcelReport
    class HtmlReport

    ReportGenerator <|-- PdfGenerator
    ReportGenerator <|-- ExcelGenerator
    ReportGenerator <|-- HtmlGenerator
    IReport <|-- PdfReport
    IReport <|-- ExcelReport
    IReport <|-- HtmlReport
    PdfGenerator --> PdfReport
    ExcelGenerator --> ExcelReport
    HtmlGenerator --> HtmlReport
```

---

## 🔴 **ANTIPATTERN: Switch Helper - Por que NÃO fazer assim!**

Você pode ver em tutoriais um padrão com **switch centralizado**:

```csharp
// ❌ ANTIPATTERN - NUNCA FAÇA!
public static class ReportFactory
{
    public static IReport Create(string format)
    {
        return format switch
        {
            "pdf" => new PdfReport(),
            "excel" => new ExcelReport(),
            "html" => new HtmlReport(),
            _ => throw new NotSupportedException()
        };
    }
}
```

```csharp
public class ExecutorFactoryMethodReport
{
    public static void Execute()
    {
        ReportGenerator pdfGenerator = new PdfGenerator();
        pdfGenerator.GenerateReportAsync();

        ReportGenerator excelGenerator = new ExcelGenerator();
        excelGenerator.GenerateReportAsync();

        ReportGenerator htmlGenerator = new HtmlGenerator();
        htmlGenerator.GenerateReportAsync();
    }
}
```

---

## 🎯 **User Input Runtime: Como Resolver por Query Parameter?**

Usuário manda: `POST /reports?format=excel` - Como o DI sabe qual resolver?

### **Exemplo com Keyed Services (.NET 8+)**

```csharp
// Program.cs - Registro com CHAVES
builder.Services.AddKeyedScoped<ReportGenerator, PdfGenerator>("pdf");
builder.Services.AddKeyedScoped<ReportGenerator, ExcelGenerator>("excel");
builder.Services.AddKeyedScoped<ReportGenerator, HtmlGenerator>("html");
```

```csharp
public static void GenerateFromFormat(IKeyedServiceProvider provider, string format)
{
    var generator = provider.GetRequiredKeyedService<ReportGenerator>(
        format.ToLower());

    generator.GenerateReportAsync();
}
```

---

## 🔄 **Diagrama de Fluxo: User Input → DI → Report**

```
User Request: POST /reports?format=excel
    ↓
Controller recebe: format="excel"
    ↓
Resolve: ReportGenerator por key "excel"
    ↓
Provider resolve: "excel" → ExcelGenerator
    ↓
ExcelGenerator.GenerateReportAsync() chamado
    ↓
CreateReport() retorna: ExcelReport
    ↓
ExcelReport.Generate()
```

---

## 📊 **Comparação: Diferentes Abordagens**

| Abordagem | Pros | Cons | Quando usar |
|-----------|------|------|-------------|
| **Switch Helper** | Simples | ❌ Viola OCP/SRP/DIP | Nunca (antipattern) |
| **Polimorfismo Puro** | OCP/SRP/DIP ✅, Testável | Instancia manual | Protótipos pequenos |
| **Keyed DI** | Native, Type-safe, Limpo | .NET 8+ only | ✅ Production (.NET 8+) |

---

## 🧪 **Teste Unitário**

```csharp
[TestClass]
public class ReportFactoryTests
{
    [TestMethod]
    public void GenerateReport_Pdf_DoesNotThrow()
    {
        // Arrange
        ReportGenerator generator = new PdfGenerator();

        // Act / Assert
        generator.GenerateReportAsync();
    }
}
```

---

## 📋 **Regra de Ouro para Junior**

```
✅ QUANDO USAR FACTORY METHOD:
• Cria UM tipo variável (relatório, conector DB, notificação)
• Algoritmo fixo (Template Method) + criação variável
• Subclasses sabem melhor qual implementação usar
• DI container resolve automaticamente

❌ QUANDO NÃO USAR:
• Precisa de MÚLTIPLOS objetos relacionados → Abstract Factory
• < 2 variações → simple new() suficiente
• Configuração estática → use appsettings
```

---

## 🏆 **Comparação: Factory Method vs Abstract Factory**

| Aspecto | Factory Method | Abstract Factory |
|---------|----------------|------------------|
| **Cria** | 1 objeto | Família (2+ objetos) |
| **Exemplo** | Relatório, Conector DB | Pagamentos (processador + recibo) |
| **Complexidade** | ⭐⭐ | ⭐⭐⭐⭐ |
| **Cliente conhece** | Abstração do creator | Factory abstrata |

---

## 📚 **Referências SOLID**

- **Open/Closed:** Factory permite novos tipos sem alterar código existente
- **Single Responsibility:** Cada creator sabe criar seu próprio produto
- **Dependency Inversion:** Cliente depende de abstração, não implementação
- **Interface Segregation:** Produtos têm contratos mínimos (`IReport`)

---

## ✨ **Resumo Executivo**

Factory Method é **simples e poderoso**: delega a criação para subclasses, mantém o algoritmo fixo na base (Template Method), e permite extensão sem quebra. Use **Keyed DI (.NET 8+)** quando o usuário escolhe o formato em runtime, e **evite switches** em production. Design pattern que **você vai usar sempre**! 🚀
