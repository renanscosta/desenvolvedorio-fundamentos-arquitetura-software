using System;

namespace DesignPatterns.Creational.AbstractFactory.Payment.Abstracts;

public class PixPaymentFactoryAbstract : PaymentAbstractFactory
{
    public PixPaymentFactoryAbstract(string environment) : base(environment)
    {
    }

    public override PaymentProcessorAbstract CreatePaymentProcessor()
    {
        return new PixProcessorPaymentAbstract();
    }

    public override ReceiptGeneratorAbstract CreateReceiptGenerator()
    {
        return new PixReceiptAbstract();
    }
}
