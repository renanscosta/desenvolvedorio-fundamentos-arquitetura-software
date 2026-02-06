using System;

namespace DesignPatterns.Creational.AbstractFactory;

public class ExecucaoAbstractyFactory
{
    public static void Executar()
    {
        var veiculoSocorro = new List<Veiculo>()
        {
            VeiculoCreator.Criar("Ford Ka", Porte.Pequeno),
            VeiculoCreator.Criar("Honda Civic", Porte.Medio),
            VeiculoCreator.Criar("Volvo FH", Porte.Grande)
        };

        veiculoSocorro.ForEach(veiculo =>
        {
            AutoSocorro.CriarAutoSocorro(veiculo.Modelo, veiculo.Porte).RealizarAtendimento();

        });
    }
}
