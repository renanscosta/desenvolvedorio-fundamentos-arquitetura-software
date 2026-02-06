# 🚨 **Desafio Facade Pattern - LMS Certificate Issuance**

## 📋 **Cenário Real: Emissão de Certificado Digital**

**Problema:** Seu LMS tem um fluxo complexo de **5 subsistemas** para emitir certificados:
```
Validação → PDF → Assinatura Digital → QR Code → Cloud Storage
```

O `CertificateIssueanceFacade` orquestra o fluxo com **5 dependências + 6 passos**, mas o **time RH/Financeiro** precisa emitir certificados **ocasionalmente** e acha o processo **complexo demais**! 😵‍💫

***

## 🏗️ **Classes Existentes (Sistema Complexo - Funciona!)**

```csharp
// 1. Validador
public class CertificateValidator
{
    public ValidationResult Validate(StudentEnrollment enrollment);
}

public class ValidationResult
{
    public bool IsValid { get; set; }
    public List<string> Issues { get; set; } = new();
}

// 2. PDF Generator  
public class PdfCertificateGenerator
{
    public byte[] GeneratePdf(CertificateData data, StudentEnrollment enrollment);
}

// 3. Assinatura Digital ICP-Brasil
public class DigitalSignatureService
{
    public DigitalSignatureService(string certificateThumbprint);
    public Task<byte[]> SignDocumentAsync(byte[] document);
}

// 4. QR Code de Verificação
public class QrCodeGenerator
{
    public byte[] GenerateVerificationQrCode(string verificationUrl);
}

// 5. Azure Blob Storage
public class CertificateStorageService
{
    public CertificateStorageService(string containerName);
    public Task<string> StoreAsync(byte[] certificateData, string fileName);
}

// DTOs
public record StudentEnrollment(string StudentId, decimal AverageGrade, int TotalHours, bool CourseCompleted);
public record CertificateData(string StudentName, string CourseName, int TotalHours, string CertificateId);
```

### Uso ATUAL (Desenvolvedores - OK)
```csharp
public class CertificateIssuanceService // Cliente atual
{
    private readonly ICertificateIssueanceFacade _facade;

    public CertificateIssuanceService(ICertificateIssueanceFacade facade)
    {
        _facade = facade;
    }

    public async Task<string> IssueCertificateAsync(
        StudentEnrollment enrollment,
        CertificateData data)
    {
        return await _facade.IssueCertificateAsync(enrollment, data);
    }
}
```

***

## 🚨 **NOVA EXIGÊNCIA DO NEGÓCIO**

**Time RH quer:**
```csharp
// ✅ ELES QUEREM ISSO (1 chamada simples!)
var facade = serviceProvider.GetService<ICertificateIssueanceFacade>();
var url = await facade.IssueCertificateAsync(enrollment, data);
Console.WriteLine($"✅ Certificado: {url}");
```

**Problemas atuais:**
```
❌ 5 dependências no construtor
❌ 6 passos sequenciais com try/catch
❌ Validações espalhadas  
❌ Time RH não entende o fluxo
❌ Controller fica gigante
```

***

## 🎯 **Onde Aplicar FACADE?**

```
👥 TIME RH ──→ ICertificateIssueanceFacade ──┐
                                     │ Orquestração interna (5 serviços):
                                     ├── CertificateValidator
                                     ├── PdfCertificateGenerator  
                                     ├── DigitalSignatureService
                                     ├── QrCodeGenerator
                                     └── CertificateStorageService
                                     │
                                   └───→ Certificate URL
```

## 📝 **Interface Esperada da Facade**

```csharp
public interface ICertificateIssueanceFacade
{
    Task<string> IssueCertificateAsync(StudentEnrollment enrollment, CertificateData data);
}
```

## 🧩 **Tarefa: Crie a Facade que:**

1. **Recebe** apenas `StudentEnrollment + CertificateData`
2. **Orquestra** os **5 subsistemas** internamente  
3. **Retorna** apenas **URL do certificado**
4. **Trata** todas validações/exceções
5. **É injetável** via DI

### Construtor esperado:
```csharp
public class CertificateIssueanceFacade : ICertificateIssueanceFacade
{
    private readonly CertificateValidator _validator;
    private readonly PdfCertificateGenerator _pdfGenerator;
    private readonly DigitalSignatureService _signer;
    private readonly QrCodeGenerator _qrGenerator;
    private readonly CertificateStorageService _storage;

    public CertificateIssueanceFacade(
        CertificateValidator validator,
        PdfCertificateGenerator pdfGenerator,
        DigitalSignatureService signer,
        QrCodeGenerator qrGenerator,
        CertificateStorageService storage)
    {
        // 5 dependências aqui 👈
    }
}
```

## 🧪 **Registro DI Necessário**
```csharp
services.AddScoped<ICertificateIssueanceFacade, CertificateIssueanceFacade>();
services.AddScoped<CertificateValidator>();
services.AddScoped<PdfCertificateGenerator>();
services.AddScoped(sp =>
    new DigitalSignatureService("MinhaChavePrivadaSuperSecreta"));
services.AddScoped<QrCodeGenerator>();
services.AddScoped(sp =>
    new CertificateStorageService("lms-certificates"));
```

## 🎉 **Resultado Esperado**

```
ANTES (RH): 50 linhas de código + 5 injeções
DEPOIS (RH): 3 linhas de código + 1 injeção

[ApiController]
public class CertificateController
{
    private readonly ICertificateIssueanceFacade _facade; // 1 dependência!

    [HttpPost("issue")]
    public async Task<IActionResult> Issue([FromBody] IssueCertificateRequest request)
    {
        var url = await _facade.IssueCertificateAsync(request.Enrollment, request.Data);
        return Ok(new { CertificateUrl = url });
    }
}
```

***

## 💡 **Dicas para Implementar:**

1. **Copie** a lógica do `CertificateIssueanceFacade` 
2. **Simplifique** para **1 método público**
3. **Centralize** validações/exceções
4. **Log** cada passo (Console.WriteLine)
5. **Ignore** `CombinePdfAndQr` (retorna PDF direto)

## 🚀 **Teste de Aceitação:**

```csharp
var enrollment = new StudentEnrollment(
    StudentId: "student-123",
    AverageGrade: 9.5m,
    TotalHours: 120,
    CourseCompleted: true);
var data = new CertificateData(
    StudentName: "Renan Costa",
    CourseName: "Design Patterns em C#",
    TotalHours: 120,
    CertificateId: "cert-456");

var url = await facade.IssueCertificateAsync(enrollment, data);
Console.WriteLine($"✅ Certificado: {url}"); 
// Deve mostrar TODOS os 5 passos no console!
```

***

**Desafio:** Transforme **5 serviços complexos** em **1 método simples** usando **Facade Pattern**! 
