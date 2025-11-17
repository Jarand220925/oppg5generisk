using oppg5generisk.models;

namespace oppg5generisk.extensions;

public static class DoorExtension
{
    private static int[] _testNumbers = [9,7,6,5];
    public static Door<int> SetDefaultPassCode(this Door<int> door)
    {
        door.NumberCode = _testNumbers;
        return door;
    }
    
}