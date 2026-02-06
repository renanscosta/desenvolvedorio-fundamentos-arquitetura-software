using System;

namespace DesignPatterns.Creational.AbstractFactory.Payment.Abstracts;

public class CardReceiptAbstract : ReceiptGeneratorAbstract
{
    public override string Generate(Payment payment, PaymentResult result)
    {
        return $"{HEADER}\n" +
        $"Card Receipt:\n" +
               $"- Amount: {payment.Amount:C}\n" +
               $"- Card Provider: {payment.Method.Provider}\n" +
               $"- Transaction ID: {result.TransactionId}\n" +
               $"- Success: {result.Success}" + GetFooter(payment.Amount);
    }
}
