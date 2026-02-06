using System;

namespace DesignPatterns.Creational.AbstractFactory.Payment.Interfaces;

public class PixPaymentProcessorInterface : IPaymentProcessor
{
    public PaymentResult ProcessAsync(Payment payment)
    {
        Console.WriteLine($"Processing PIX payment of {payment.Amount:C}");

        return new PaymentResult(
            Success: true,
            TransactionId: payment.Id.ToString()
        );
    }
}
