using System;

namespace DesignPatterns.Creational.AbstractFactory;

//Fábrica concreta responsável por criar objetos relacionados a veículos pequenos
public class SocorroVeiculoPequenoFactory : AutoSocorroFactory
{
    public override Guincho CriarGuincho()
    {
        return GuinchoCreator.Criar(Porte.Pequeno);
    }

    public override Veiculo CriarVeiculo(string modelo, Porte porte)
    {
        return VeiculoCreator.Criar(modelo, porte);
    }
}