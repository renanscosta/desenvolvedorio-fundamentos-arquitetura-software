using System;

namespace DesignPatterns.Creational.AbstractFactory;

//Classe abstrata que representa a fabrica de veículos
public abstract class Veiculo
{
    public string Modelo { get; }
    public Porte Porte { get; }

    protected Veiculo(string modelo, Porte porte)
    {
        Modelo = modelo;
        Porte = porte;
    }
}

public class VeiculoPequeno : Veiculo
{
    public VeiculoPequeno(string modelo) : base(modelo, Porte.Pequeno) { }
}
public class VeiculoMedio : Veiculo
{
    public VeiculoMedio(string modelo) : base(modelo, Porte.Medio) { }
}
public class VeiculoGrande : Veiculo
{
    public VeiculoGrande(string modelo) : base(modelo, Porte.Grande) { }
}
public static class VeiculoCreator
{
    public static Veiculo Criar(string modelo, Porte porte)
    {
        return porte switch
        {
            Porte.Pequeno => new VeiculoPequeno(modelo),
            Porte.Medio => new VeiculoMedio(modelo),
            Porte.Grande => new VeiculoGrande(modelo),
            _ => throw new ArgumentOutOfRangeException(nameof(porte), "Porte de veículo desconhecido")
        };
    }
}
