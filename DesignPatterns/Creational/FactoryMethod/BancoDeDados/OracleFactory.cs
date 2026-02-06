using System;

namespace DesignPatterns.Creational.FactoryMethod.BancoDeDados;

public class OracleFactory : DbFactory
{
    public override DbConnector CreateConnector(string connectionString)
    {
        return new OracleConnector(connectionString);
    }
}
