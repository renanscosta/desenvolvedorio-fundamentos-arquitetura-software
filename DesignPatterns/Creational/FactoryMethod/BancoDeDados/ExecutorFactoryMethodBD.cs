using System;

namespace DesignPatterns.Creational.FactoryMethod.BancoDeDados;

public class ExecutorFactoryMethodBD
{
    public static void Execute()
    {
        var sqlcnn = DbFactory.GetFactory(Database.SqlServer)
            .CreateConnector("Server=localhost;Database=MinhaBase;User Id=meuUsuario;Password=minhaSenha;")
            .Connect();

        sqlcnn.ExecuteCommand("SELECT * FROM TabelaSqlServer");
        sqlcnn.Close();

        var oracleCnn = DbFactory.GetFactory(Database.Oracle)
            .CreateConnector("Data Source=meuOracleDB;User Id=meuUsuario;Password=minhaSenha;")
            .Connect();

        oracleCnn.ExecuteCommand("SELECT * FROM TabelaOracle");
        oracleCnn.Close();
    }
}
