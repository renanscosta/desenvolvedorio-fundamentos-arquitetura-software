namespace DesignPatterns.Creational.AbstractFactory.Payment;

public class Payment
{
    public Guid Id { get; init; }
    public decimal Amount { get; init; }
    public PaymentMethod Method { get; init; }
    public PaymentStatus Status { get; private set; }

    public static Payment Create(decimal amount, PaymentMethod method) =>
        new() { Id = Guid.NewGuid(), Amount = amount, Method = method, Status = PaymentStatus.Pending };

    public void Process() => Status = PaymentStatus.Processed;
}

public record PaymentMethod(string Type, string Provider);

public enum PaymentStatus { Pending, Processed }
public record PaymentResult(bool Success, string TransactionId);