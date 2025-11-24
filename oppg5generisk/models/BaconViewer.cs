namespace oppg5generisk.models;

public abstract class BaconViewer
{
    public void LookAtBacon()
    {
        Console.WriteLine($"this looks fine");
    }

    public abstract void SmellBacon();
}