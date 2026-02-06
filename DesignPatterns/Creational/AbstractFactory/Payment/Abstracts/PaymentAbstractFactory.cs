using System;

namespace DesignPatterns.Creational.AbstractFactory.Payment.Abstracts;

//Factory
public abstract class PaymentAbstractFactory
{
    // Estado compartilhado
    protected readonly string _environment;

    protected PaymentAbstractFactory(string environment) => _environment = environment;
    public abstract PaymentProcessorAbstract CreatePaymentProcessor();
    public abstract ReceiptGeneratorAbstract CreateReceiptGenerator();
}

//Produtos
public abstract class ReceiptGeneratorAbstract
{
    protected const string HEADER = "=== RECIBO LMS ===";
    protected string GetFooter(decimal amount) => $"Total: R$ {amount}";
    public abstract string Generate(Payment payment, PaymentResult result);
}

//Produtos
public abstract class PaymentProcessorAbstract
{
    public abstract PaymentResult ProcessAsync(Payment payment);

    // Comum: validação
    protected static void Validate(Payment payment)
    {
        if (payment.Amount <= 0) throw new ArgumentException("Invalid amount");
    }
}