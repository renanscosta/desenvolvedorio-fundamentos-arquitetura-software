using System;

namespace DesignPatterns.Creational.AbstractFactory.Payment.Abstracts;

public class ClientePaymentAbstract
{
    public static void Execute()
    {
        PaymentAbstractFactory factory = new CardPaymentFactoryAbstract("Production");
        var processor = factory.CreatePaymentProcessor();
        var receiptGenerator = factory.CreateReceiptGenerator();

        var payment = Payment.Create(100.00m, new PaymentMethod("Card", "Visa"));

        var result = processor.ProcessAsync(payment);
        var receipt = receiptGenerator.Generate(payment, result);

        Console.WriteLine(receipt);
    }
}
