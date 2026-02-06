using System;

namespace DesignPatterns.Creational.AbstractFactory.Payment.Interfaces;

public interface IPaymentFactory
{
    IPaymentProcessor CreatePaymentProcessor();
    IReceiptGenerator CreateReceiptGenerator();
}

public interface IPaymentProcessor
{
    PaymentResult ProcessAsync(Payment payment);
}

public interface IReceiptGenerator
{
    string Generate(Payment payment, PaymentResult result);
}