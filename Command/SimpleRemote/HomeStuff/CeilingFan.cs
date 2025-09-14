namespace SimpleRemote.HomeStuff;

public class CeilingFan(string name = "UNKNOWN")
{
    public const int HIGH = 3;
    public const int MEDIUM = 2;
    public const int LOW = 1;
    public const int OFF = 0;
    public int Speed { get; private set; } = 0;

    public void On()
    {
        WriteToConsole();
    }

    public void High()
    {
        Speed = HIGH;
        WriteToConsole();
    }

    public void Medium()
    {
        Speed = MEDIUM;
        WriteToConsole();
    }

    public void Low()
    {
        Speed = LOW;
        WriteToConsole();
    }

    public void Off()
    {
        Speed = OFF;
        WriteToConsole();
    }

    private void WriteToConsole()
    {
        Console.WriteLine($"{name} ceiling fan is {Map()}");
    }

    private string Map()
    {
        return Speed switch
        {
            3 => "high",
            2 => "medium",
            1 => "low",
            0 => "off",
            _ => throw new ArgumentOutOfRangeException(),
        };
    }
}
