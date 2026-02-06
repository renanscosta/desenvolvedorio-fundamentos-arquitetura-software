using System;

namespace DesignPatterns.Creational.AbstractFactory.Payment.Interfaces;

public class CardReceiptInterface : IReceiptGenerator
{
    public string Generate(Payment payment, PaymentResult result)
    {
        return $"Card Receipt:\n" +
               $"- Amount: {payment.Amount:C}\n" +
               $"- Card Provider: {payment.Method.Provider}\n" +
               $"- Transaction ID: {result.TransactionId}\n" +
               $"- Success: {result.Success}";
    }
}
