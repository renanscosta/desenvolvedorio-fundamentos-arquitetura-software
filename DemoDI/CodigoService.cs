using System;

namespace DemoDI;

public class CodigoService
{
    //public ITransient Transient { get; }
    public ITransient Transient { get; }
    //public ISingleton Singleton { get; }
    public CodigoService(ITransient transient)
    {
        //Transient = transient;
        Transient = transient;
        //Singleton = singleton;
    }
}
