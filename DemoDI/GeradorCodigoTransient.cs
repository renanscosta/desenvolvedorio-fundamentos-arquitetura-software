using System;

namespace DemoDI;

public class GeradorCodigoTransient : IScoped
{
    public Guid Id => Guid.NewGuid();
}
