using System;

namespace DesignPatterns.Creational.AbstractFactory.Payment.Interfaces;

public class CardPaymentFactoryInterface : IPaymentFactory
{
    public IPaymentProcessor CreatePaymentProcessor()
    {
        return new CardPaymentProcessorInterface();
    }

    public IReceiptGenerator CreateReceiptGenerator()
    {
        return new CardReceiptInterface();
    }
}
