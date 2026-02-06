using System;

namespace DesignPatterns.Creational.AbstractFactory.Payment.Abstracts;

public class PixReceiptAbstract : ReceiptGeneratorAbstract
{
    public override string Generate(Payment payment, PaymentResult result)
    {
        return $"{HEADER}\n" +
        $"PIX Receipt:\n" +
               $"- Amount: {payment.Amount:C}\n" +
               $"- Bank: {payment.Method.Provider}\n" +
               $"- Transaction ID: {result.TransactionId}\n" +
               $"- Success: {result.Success}" + GetFooter(payment.Amount);
    }
}
