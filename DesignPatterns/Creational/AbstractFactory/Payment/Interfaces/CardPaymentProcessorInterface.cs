using System;

namespace DesignPatterns.Creational.AbstractFactory.Payment.Interfaces;

public class CardPaymentProcessorInterface : IPaymentProcessor
{
    public PaymentResult ProcessAsync(Payment payment)
    {
        Console.WriteLine($"Processing Card payment of {payment.Amount:C}");

        return new PaymentResult(
            Success: true,
            TransactionId: payment.Id.ToString()
        );
    }
}
