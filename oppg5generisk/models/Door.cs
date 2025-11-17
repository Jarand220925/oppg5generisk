using System.Numerics;
using System.Reflection.Metadata.Ecma335;

namespace oppg5generisk.models;

public class Door<T> where T: INumber<T>
{

    public T[] Numbers {get; set;}
    public T[] NumberCode {get; set;}

    
    private T[] _testTNumbers {get; set;}
    
    /// <summary>
    /// 
    /// </summary>
    /// <param name="passCode"></param>
    public Door(T[] passCode)
    {
        NumberCode = passCode;
        Console.WriteLine($"passcode: {string.Join(" ",passCode)}");
        //NumberCode = NewPassCode(int[] _ = _testNumbers);
    }

    public TL[] NewPassCode<TL>(TL[] passCode)
    where TL: INumber<TL>
    {
        Console.WriteLine($"New passcode: {string.Join("",passCode)}");
        return passCode;
    }
    
    public static TL Add<TL>(TL num1, TL num2)

        where TL: INumber<TL>

    {

        return num1 + num2;

    }
    
    public void NumPad()
    {
        
    }
    
    
}