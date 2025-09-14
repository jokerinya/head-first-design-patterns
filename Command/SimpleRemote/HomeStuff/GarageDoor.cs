namespace SimpleRemote.HomeStuff;

public class GarageDoor(Light? light = null, string? name = "")
{
    public void Up()
    {
        Console.WriteLine($"Garage is moving up!");
        Console.WriteLine($"Garage door is open!");
    }

    public void Down()
    {
        Console.WriteLine($"Garage is moving down!");
    }

    public void Stop()
    {
        Console.WriteLine($"Garage is moving stopped!");
    }

    public void LightOn()
    {
        light?.On();
    }

    public void LightOff()
    {
        light?.Off();
    }
}
