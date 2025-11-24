using oppg5generisk.extensions;
using oppg5generisk.models;

namespace oppg5generisk;

class Program
{
    static void Main(string[] args)
    {

        int[] code = [1,2,3,5];
        string[] testStringArray = ["sss", "www", "ddd"];
        Door<int> someDoor = new(code);
        Door<double> someOtherDoor = new(code.Select(num => (double)num).ToArray());
        Bacon<int,string> newBacon = new();
        newBacon.LookAtBacon();
        Console.WriteLine($"");
        
        someDoor.SetDefaultPassCode();
        someDoor.NewPassCode(someDoor.NumberCode);
        
        Console.WriteLine($"Door.add {Door<int>.Add(5.2,4.1)}");
        Console.WriteLine($"Door.add {Door<double>.Add(5.2,4.1)}");
        //NumberCode = NewPassCode<T[]>(_testNumbers, 1);
        
        var objStack = new ObjectStack(10);

        objStack.Push(43);

        objStack.Push("Hello!");  // Blander datatyper

        var obj = objStack.Pop(); // Returnerer object, typecasting nødvendig
        Console.WriteLine(objStack.Peek());
    }
}


public class ObjectStack

{

    private int _position;

    private object[] _data;



    public ObjectStack(int stackSize)

    {

        _data = new object[stackSize];

    }



    public void Push(object obj) => _data[_position++] = obj;



    public object Pop() => _data[--_position];
    
    public object Peek() => _data[0];

}