using System;

namespace DesignPatterns.Creational.AbstractFactory.Payment.Interfaces;

public class PixPaymentFactoryInterface : IPaymentFactory
{
    public IPaymentProcessor CreatePaymentProcessor()
    {
        return new PixPaymentProcessorInterface();
    }

    public IReceiptGenerator CreateReceiptGenerator()
    {
        return new PixReceiptInterface();
    }
}
