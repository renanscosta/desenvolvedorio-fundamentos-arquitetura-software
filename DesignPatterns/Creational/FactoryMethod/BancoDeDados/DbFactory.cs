using System;

namespace DesignPatterns.Creational.FactoryMethod.BancoDeDados;

// Factory Method. Aqui é onde definimos o método de criação de objetos.
public abstract class DbFactory
{
    // Método de fábrica abstrato (também será implementado como Factory Method nas subclasses)
    public abstract DbConnector CreateConnector(string connectionString);
    public static DbFactory GetFactory(Database database)
    {
        DbFactory factory = database switch
        {
            Database.SqlServer => new SqlServerFactory(),
            Database.Oracle => new OracleFactory(),
            _ => throw new NotSupportedException("Database not supported")
        };

        return factory;
    }
}

public enum Database
{
    SqlServer,
    Oracle
}