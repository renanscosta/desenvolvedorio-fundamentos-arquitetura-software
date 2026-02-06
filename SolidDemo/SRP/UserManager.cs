using System;

namespace SolidDemo.SRP;

public class UserManager
{
    public string Nome { get; set; }
    public string Email { get; set; }

    public UserManager(string nome, string email)
    {
        Nome = nome;
        Email = email;
    }

}