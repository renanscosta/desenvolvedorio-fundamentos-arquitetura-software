using System;

namespace DesignPatterns.Creational.AbstractFactory;

public class AutoSocorro
{
    private readonly Veiculo _veiculo;
    private readonly Guincho _guincho;

    public AutoSocorro(AutoSocorroFactory factory, Veiculo veiculo)
    {
        _veiculo = factory.CriarVeiculo(veiculo.Modelo, veiculo.Porte);
        _guincho = factory.CriarGuincho();
    }

    public void RealizarAtendimento()
    {
        _guincho.Socorrer(_veiculo);
    }

    public static AutoSocorro CriarAutoSocorro(string modelo, Porte porte)
    {
        AutoSocorroFactory factory = porte switch
        {
            Porte.Pequeno => new SocorroVeiculoPequenoFactory(),
            Porte.Medio => new SocorroVeiculoMedioFactory(),
            Porte.Grande => new SocorroVeiculoGrandeFactory(),
            _ => throw new ArgumentException("Porte de veículo inválido")
        };

        Veiculo veiculo = VeiculoCreator.Criar(modelo, porte);
        return new AutoSocorro(factory, veiculo);
    }
}
