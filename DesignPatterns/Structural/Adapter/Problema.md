# 🚨 **Desafio Adapter Pattern - LMS Email Integration**

## 📋 **Cenário Real: Integração com Provedor Externo de Email**

**Problema:** Seu LMS tem um sistema de **notificações** funcionando perfeitamente com **EmailNotificationService** interno. 

**Nova exigência:** Migrar para **SendGrid** (provedor externo) por melhor **deliverability** e **custo**.

**Problema:** A API do SendGrid é **COMPLETAMENTE INCOMPATÍVEL** com seu contrato atual!

***

## 🏗️ **Classes Existentes (Sistema Funcionando)**

### Contrato Esperado pelo LMS
```csharp
public interface INotificationService
{
    Task SendAsync(string toEmail, string subject, string body);
}
```

### Implementação Atual (Funcionando!)
```csharp
public class EmailNotificationService : INotificationService
{
    public async Task SendAsync(string toEmail, string subject, string body)
    {
        Console.WriteLine($"📧 Enviando email para {toEmail}");
        Console.WriteLine($"   Assunto: {subject}");
        Console.WriteLine($"   Corpo: {body}");
        await Task.Delay(100); // Simula envio
    }
}
```

### Cliente LMS (Perfeito - NÃO ALTERAR!)
```csharp
public class NotificationService
{
    private readonly INotificationService _emailService;

    public NotificationService(INotificationService emailService)
    {
        _emailService = emailService;
    }

    public async Task SendEnrollmentConfirmationAsync(string studentEmail, string courseName)
    {
        var notification = new Notification(
            studentEmail,
            "Matrícula Confirmada!",
            $"Sua matrícula no curso '{courseName}' foi confirmada!"
        );

        await _emailService.SendAsync(notification.ToEmail, notification.Subject, notification.Body);
    }

    public async Task SendGradeNotificationAsync(string studentEmail, string courseName, decimal grade)
    {
        var notification = new Notification(
            studentEmail,
            "Nota Lançada",
            $"Sua nota {grade} no curso '{courseName}' foi lançada."
        );

        await _emailService.SendAsync(notification.ToEmail, notification.Subject, notification.Body);
    }
}

public record Notification(string ToEmail, string Subject, string Body);
```

**✅ Uso atual funciona perfeitamente:**
```csharp
var service = new NotificationService(new EmailNotificationService());
await service.SendEnrollmentConfirmationAsync("aluno@lms.com", "DDD Avançado");
```

***

## 🚨 **NOVA BIBLIOTECA SENDGRID (INCOMPATÍVEL!)**

```csharp
// 🎯 PROBLEMA: API TOTALMENTE DIFERENTE!
public interface ISendgridNotificationService
{
    Task SendMessageAsync(SendGridMessage message);
}

public class SendGridClient : ISendgridNotificationService
{
    private readonly string ApiKey;
    public SendGridClient(string apiKey)
    {
        ApiKey = apiKey;
    }

    // INTERFACE INCOMPATÍVEL!
    public async Task SendMessageAsync(SendGridMessage message)
    {
        Console.WriteLine($"SendGrid: Enviando via API Key {ApiKey}");
        Console.WriteLine($"   Para: {message.To}");
        Console.WriteLine($"   TemplateId: {message.TemplateId}");
        foreach (var data in message.DynamicTemplateData)
        {
            Console.WriteLine($"   {data.Key}: {data.Value}");
        }
        await Task.Delay(200);
    }
}

public class SendGridMessage
{
    public string To { get; set; } = string.Empty;
    public string TemplateId { get; set; } = string.Empty; // SendGrid usa TEMPLATES!
    public Dictionary<string, string> DynamicTemplateData { get; set; } = new();
}
```

## 💥 **CONFLITO IDENTIFICADO**

```
LMS ESPERA:                    SENDGRID OFERECE:
INotificationService          SendGridClient (ISendgridNotificationService)
├── SendAsync(email, subject, body)    ├── SendMessageAsync(SendGridMessage)
                                       └── TemplateId + DynamicTemplateData
```

```
ANTES (funciona):  
NotificationService → EmailNotificationService.SendAsync(email, subject, body)

DEPOIS (QUEBRADO):
NotificationService → ??? → SendGridClient.SendMessageAsync(Message)
```

***

## 🎯 **Onde Aplicar ADAPTER?**

```
NotificationService ──┐
                      │ ESPERA: SendAsync(email, subject, body)
                      │
                    👇
                 INotificationService  
                      │
                    👇 CRIE AQUI O ADAPTER!
              SendGridAdapter ──→ SendGridClient
                                       ↓
                                 SendMessageAsync(Message)
```

## 📝 **Assinatura Esperada do Adapter**

```csharp
public class SendGridAdapter : INotificationService
{
    private readonly ISendgridNotificationService _sendGridNotificationService;

    public SendGridAdapter(ISendgridNotificationService sendGridNotificationService)
    {
        _sendGridNotificationService = sendGridNotificationService;
    }

    public async Task SendAsync(string toEmail, string subject, string body)
    {
        var message = new SendGridMessage
        {
            To = toEmail,
            TemplateId = "d-1234567890abcdef1234567890abcdef",
            DynamicTemplateData = new Dictionary<string, string>
            {
                { "subject", subject },
                { "body", body }
            }
        };

        await _sendGridNotificationService.SendMessageAsync(message);
    }
}
```

---

## ✅ **Resolução do Problema (Implementação Real)**

O adapter já está implementado em **SendGridAdapter** e permite usar o `NotificationService` sem alterações.

```csharp
var emailService = new EmailNotificationService();
var notificationService = new NotificationService(emailService);

var sendGridNotification = new SendGridAdapter(new SendGridClient(Guid.NewGuid().ToString()));
var notificationServiceWithSendGrid = new NotificationService(sendGridNotification);

await notificationService.SendEnrollmentConfirmationAsync("aluno@lms.com", "DDD Avançado");
await notificationService.SendGradeNotificationAsync("aluno@lms.com", "DDD Avançado", 9.5m);

Console.WriteLine("\n--- Usando SendGrid via Adapter ---\n");

await notificationServiceWithSendGrid.SendEnrollmentConfirmationAsync("aluno@lms.com", "DDD Avançado");
await notificationServiceWithSendGrid.SendGradeNotificationAsync("aluno@lms.com", "DDD Avançado", 9.5m);
```

## 🧩 **Tarefa: Crie o Adapter que:**

1. **Implementa** `INotificationService`
2. **Mapeia** `SendAsync(email, subject, body)` → `SendMessageAsync(SendGridMessage)`
3. **Converte** texto simples → template SendGrid:
   ```
   email     → message.To
   subject   → message.DynamicTemplateData["subject"]
    body      → message.DynamicTemplateData["body"]
    TemplateId → "d-1234567890abcdef1234567890abcdef" (fixo)
   ```
4. **É injetável** via DI

## 🧪 **Registro DI Necessário**
```csharp
services.AddSingleton<ISendgridNotificationService>(sp =>
    new SendGridClient("SG.xxxxxxxxxxxxxxxxxxxxx"));
services.AddScoped<INotificationService, SendGridAdapter>();
```

## 🎉 **Resultado Esperado**

```
ANTES: NotificationService(new EmailNotificationService())  
DEPOIS: NotificationService(new SendGridAdapter(sendGridClient))

// MESMO CÓDIGO LMS funcionando com SendGrid!
await notificationService.SendEnrollmentConfirmationAsync("aluno@lms.com", "DDD");
```

**Console deve mostrar:**
```
SendGrid: Enviando via API Key SG.xxx
   Para: aluno@lms.com
    TemplateId: d-1234567890abcdef1234567890abcdef
```

## 🚀 **Teste de Aceitação:**

```csharp
var sendGrid = new SendGridClient("SG.test-key");
var adapter = new SendGridAdapter(sendGrid); // 👈 SEU ADAPTER!
var service = new NotificationService(adapter);

await service.SendEnrollmentConfirmationAsync("aluno@lms.com", "DDD Avançado");
// NotificationService NÃO MUDA! Funciona com SendGrid! ✨
```

***

## 💡 **Dicas para Implementar:**

1. **Construtor** recebe `ISendgridNotificationService`
2. **`SendAsync`** cria `SendGridMessage`
3. **TemplateId** fixo: `"d-1234567890abcdef1234567890abcdef"`
4. **DynamicTemplateData** com `subject` e `body`
5. **Console.WriteLine** para debug

## 📊 **Antes vs Depois**

| Aspecto | Sem Adapter | Com Adapter |
|---------|-------------|-------------|
| **NotificationService** | Alterado | **Zero mudança** |
| **Controllers** | Alterados | **Zero mudança** |
| **Testes** | Refatorados | **Funcionam iguais** |
| **Acoplamento** | Alto | **Zero** |

***

**Desafio:** Faça o `NotificationService` funcionar com **SendGrid SEM ALTERAR UMA LINHA** do LMS usando **Adapter Pattern**!