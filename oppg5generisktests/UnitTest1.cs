using System.Xml.Linq;
using oppg5generisk.models;

namespace oppg5generisktests;

public class UnitTest1
{
    [Fact]
    public void Test1()
    {
    }
    
    /// <summary>
    /// Sjekker om ett objekt blir lagd med en samling av heltall(1,2 og 3 i dette tilfelle).
    /// </summary>
    [Fact]
    public static void TestCreatingNewDoor()
    {
        //arrange
        var obj = new Door<int>([1,2,3]);
        //assert
        Assert.NotNull(obj);
    }
}