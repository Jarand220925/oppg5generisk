using oppg5generisk.interfaces;

namespace oppg5generisk.models;

public class Bacon<T,TC> : BaconViewer ,IFry<T>
{
    public Bacon()
    {
        
    }

    public Bacon(T howWellDone)
    {
        Console.WriteLine($"Bacon is: {"uu"}");
        
    }


    public override void SmellBacon()
    {
        throw new NotImplementedException();
    }
}