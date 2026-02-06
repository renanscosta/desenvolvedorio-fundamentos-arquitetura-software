using System;
using Microsoft.Extensions.DependencyInjection;

namespace DesignPatterns.Creational.Singleton;

public class ExecutorSingleton
{
    public static void Execute()
    {
        var balancer1 = LoadBalancer.GetInstance();
        var balancer2 = LoadBalancer.GetInstance();
        var balancer3 = LoadBalancer.GetInstance();
        var balancer4 = LoadBalancer.GetInstance();

        if (balancer1 == balancer2 && balancer2 == balancer3 && balancer3 == balancer4)
        {
            Console.WriteLine("Todos os objetos são a mesma instância.");
        }

        Console.WriteLine($"Servidores disponíveis balancer {balancer1.Name}:");
        foreach (var server in balancer1.Servers)
        {
            Console.WriteLine($"Servidor: {server.Name}, IP: {server.IP}");
        }
        Console.WriteLine("==============================");
        Console.WriteLine($"Servidores disponíveis balancer {balancer2.Name}:");
        foreach (var server in balancer2.Servers)
        {
            Console.WriteLine($"Servidor: {server.Name}, IP: {server.IP}");
        }
        Console.WriteLine("==============================");
        Console.WriteLine($"Servidores disponíveis balancer {balancer3.Name}:");
        foreach (var server in balancer3.Servers)
        {
            Console.WriteLine($"Servidor: {server.Name}, IP: {server.IP}");
        }
        Console.WriteLine("==============================");
        Console.WriteLine($"Servidores disponíveis balancer {balancer4.Name}:");
        foreach (var server in balancer4.Servers)
        {
            Console.WriteLine($"Servidor: {server.Name}, IP: {server.IP}");
        }

    }
    public static void ExecuteWithDI()
    {
        using var serviceProvider = new ServiceCollection()
            .AddSingleton<SingletonDI>()
            .BuildServiceProvider();

        var balancer1 = serviceProvider.GetService<SingletonDI>();
        var balancer2 = serviceProvider.GetService<SingletonDI>();
        var balancer3 = serviceProvider.GetService<SingletonDI>();
        var balancer4 = serviceProvider.GetService<SingletonDI>();

        if (balancer1 == balancer2 && balancer2 == balancer3 && balancer3 == balancer4)
        {
            Console.WriteLine("Todos os objetos são a mesma instância.");
        }

        Console.WriteLine($"Servidores disponíveis balancer {balancer1.Name}:");
        foreach (var server in balancer1.Servers)
        {
            Console.WriteLine($"Servidor: {server.Name}, IP: {server.IP}");
        }
        Console.WriteLine("==============================");
        Console.WriteLine($"Servidores disponíveis balancer {balancer2.Name}:");
        foreach (var server in balancer2.Servers)
        {
            Console.WriteLine($"Servidor: {server.Name}, IP: {server.IP}");
        }
        Console.WriteLine("==============================");
        Console.WriteLine($"Servidores disponíveis balancer {balancer3.Name}:");
        foreach (var server in balancer3.Servers)
        {
            Console.WriteLine($"Servidor: {server.Name}, IP: {server.IP}");
        }
        Console.WriteLine("==============================");
        Console.WriteLine($"Servidores disponíveis balancer {balancer4.Name}:");
        foreach (var server in balancer4.Servers)
        {
            Console.WriteLine($"Servidor: {server.Name}, IP: {server.IP}");
        }
    }
}
