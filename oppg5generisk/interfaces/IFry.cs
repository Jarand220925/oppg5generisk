namespace oppg5generisk.interfaces;

public interface IFry<T>
{
    public T Fry(T strip)
    {
        return strip;
    }

    public void Write(string sumtn)
    {
        Console.WriteLine(sumtn);
    }
}