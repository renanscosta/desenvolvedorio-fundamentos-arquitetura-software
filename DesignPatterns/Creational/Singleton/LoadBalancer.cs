using System;

namespace DesignPatterns.Creational.Singleton;

public sealed class LoadBalancer
{
    private static readonly LoadBalancer _instance = new LoadBalancer();
    public readonly string Name = $"LoadBalancerInstance {Guid.NewGuid()}";

    private LoadBalancer()
    {
        Servers = new List<Server>
        {
            new Server("Server1", "192.168.1.1"),
            new Server("Server2", "192.168.1.2"),
            new Server("Server3", "192.168.1.3"),
            new Server("Server4", "192.168.1.4"),
            new Server("Server5", "192.168.1.5")
        };
    }

    public List<Server> Servers { get; }

    public static LoadBalancer GetInstance() => _instance;
}

public class Server
{
    public Guid Id { get; }
    public string Name { get; set; }
    public string IP { get; set; }

    public Server(string name, string ip)
    {
        Id = Guid.NewGuid();
        Name = name;
        IP = ip;
    }
}
