using System;

namespace DesignPatterns.Creational.AbstractFactory;

//Classe abstrata que define o que uma fábrica de Auto Socorro deve implementar
//Também poderia ser uma interface
public abstract class AutoSocorroFactory
{
    public abstract Guincho CriarGuincho();
    public abstract Veiculo CriarVeiculo(string modelo, Porte porte);
}
