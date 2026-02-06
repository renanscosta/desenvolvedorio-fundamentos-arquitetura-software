using System;

namespace DesignPatterns.Creational.AbstractFactory.Payment.Interfaces;

public class PixPaymentFactory : IPaymentFactory
{
    public IPaymentProcessor CreatePaymentProcessor()
    {
        throw new NotImplementedException();
    }

    public IReceiptGenerator CreateReceiptGenerator()
    {
        throw new NotImplementedException();
    }
}
