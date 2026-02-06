using System;

namespace DemoDI;

public class GeradorCodigo : ITransient
{
    public GeradorCodigo(IScoped scoped)
    {
        Id = scoped.Id;
    }

    public Guid Id { get; private set; }
}
