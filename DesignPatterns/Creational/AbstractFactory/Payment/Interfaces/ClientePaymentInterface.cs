using System;

namespace DesignPatterns.Creational.AbstractFactory.Payment.Interfaces;

public class ClientePaymentInterface
{
    public static void Execute()
    {
        IPaymentFactory paymentFactory;

        // Escolha do tipo de pagamento (pode ser baseado em configuração, entrada do usuário, etc.)
        string paymentType = "Pix"; // Exemplo: "Pix" ou "Card"

        if (paymentType == "Pix")
        {
            paymentFactory = new PixPaymentFactoryInterface();
        }
        else if (paymentType == "Card")
        {
            paymentFactory = new CardPaymentFactoryInterface();
        }
        else
        {
            throw new NotSupportedException("Tipo de pagamento não suportado.");
        }

        // Criação dos produtos usando a fábrica abstrata
        IPaymentProcessor paymentProcessor = paymentFactory.CreatePaymentProcessor();
        IReceiptGenerator receiptGenerator = paymentFactory.CreateReceiptGenerator();

        // Exemplo de uso
        Payment payment = Payment.Create(150.00m, new PaymentMethod(paymentType, "ProviderX"));

        PaymentResult result = paymentProcessor.ProcessAsync(payment);
        string receipt = receiptGenerator.Generate(payment, result);

        Console.WriteLine(receipt);
    }
}
