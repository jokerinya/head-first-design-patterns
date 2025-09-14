namespace HomeTheater;

public class TheaterLights
{
    private const string name = "Theater Lights";

    public void On() => Console.WriteLine($" {name} is on");

    public void Off() => Console.WriteLine($"{name} is off");
}
