using System;

namespace DesignPatterns.Creational.AbstractFactory;

//Classe abstrata que define a fábrica de guinchos
public abstract class Guincho
{
    public Porte Porte { get; set; }
    protected Guincho(Porte porte)
    {
        Porte = porte;
    }

    public abstract void Socorrer(Veiculo veiculo);
}

public class GuinchoPequeno : Guincho
{
    public GuinchoPequeno() : base(Porte.Pequeno) { }

    public override void Socorrer(Veiculo veiculo)
    {
        Console.WriteLine($"Socorrendo veículo pequeno: {veiculo.Modelo} com guincho pequeno.");
    }
}
public class GuinchoMedio : Guincho
{
    public GuinchoMedio() : base(Porte.Medio) { }

    public override void Socorrer(Veiculo veiculo)
    {
        Console.WriteLine($"Socorrendo veículo médio: {veiculo.Modelo} com guincho médio.");
    }
}

public class GuinchoGrande : Guincho
{
    public GuinchoGrande() : base(Porte.Grande) { }

    public override void Socorrer(Veiculo veiculo)
    {
        Console.WriteLine($"Socorrendo veículo grande: {veiculo.Modelo} com guincho grande.");
    }
}

public static class GuinchoCreator
{
    public static Guincho Criar(Porte porte)
    {
        return porte switch
        {
            Porte.Pequeno => new GuinchoPequeno(),
            Porte.Medio => new GuinchoMedio(),
            Porte.Grande => new GuinchoGrande(),
            _ => throw new ArgumentOutOfRangeException(nameof(porte), "Porte de guincho desconhecido")
        };
    }
}