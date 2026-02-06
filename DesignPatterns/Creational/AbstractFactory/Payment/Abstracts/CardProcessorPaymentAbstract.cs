using System;

namespace DesignPatterns.Creational.AbstractFactory.Payment.Abstracts;

public class CardProcessorPaymentAbstract : PaymentProcessorAbstract
{
    public override PaymentResult ProcessAsync(Payment payment)
    {
        Console.WriteLine($"Processing Card payment of {payment.Amount:C}");

        return new PaymentResult(
            Success: true,
            TransactionId: payment.Id.ToString()
        );
    }
}
