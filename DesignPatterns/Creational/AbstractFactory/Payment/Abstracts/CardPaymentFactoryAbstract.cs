using System;

namespace DesignPatterns.Creational.AbstractFactory.Payment.Abstracts;

public class CardPaymentFactoryAbstract : PaymentAbstractFactory
{
    public CardPaymentFactoryAbstract(string environment) : base(environment)
    {
    }

    public override PaymentProcessorAbstract CreatePaymentProcessor()
    {
        return new CardProcessorPaymentAbstract();
    }

    public override ReceiptGeneratorAbstract CreateReceiptGenerator()
    {
        return new CardReceiptAbstract();
    }
}