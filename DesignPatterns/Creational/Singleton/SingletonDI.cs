using System;

namespace DesignPatterns.Creational.Singleton;

public class SingletonDI
{
    public readonly string Name;

    public SingletonDI()
    {
        Name = $"LoadBalancerInstance {Guid.NewGuid()}";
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
}