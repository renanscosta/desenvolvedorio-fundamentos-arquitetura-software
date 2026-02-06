using System;

namespace DesignPatterns.Creational.AbstractFactory.Payment.Interfaces;

public class PixReceiptInterface : IReceiptGenerator
{
    public string Generate(Payment payment, PaymentResult result)
    {
        return $"PIX Receipt:\n" +
               $"- Amount: {payment.Amount:C}\n" +
               $"- Bank: {payment.Method.Provider}\n" +
               $"- Transaction ID: {result.TransactionId}\n" +
               $"- Success: {result.Success}";
    }
}
