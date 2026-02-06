using System;

namespace DesignPatterns.Creational.AbstractFactory.Payment.Abstracts;

public class PixProcessorPaymentAbstract : PaymentProcessorAbstract
{
    public override PaymentResult ProcessAsync(Payment payment)
    {
        Console.WriteLine($"Processing PIX payment of {payment.Amount:C}");

        return new PaymentResult(
            Success: true,
            TransactionId: payment.Id.ToString()
        );
    }
}
