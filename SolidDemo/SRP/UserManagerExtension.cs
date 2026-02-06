using System;

namespace SolidDemo.SRP;

public static class UserManagerExtension
{
    public static void SendWelcomeEmail(this UserManager user)
    {
        // Lógica para enviar email de boas-vindas
        Console.WriteLine($"Olá {user.Nome}, bem-vindo ao nosso sistema!");
        Console.WriteLine($"Enviando email de boas-vindas para {user.Email}");

        Console.ReadLine();
    }
}
