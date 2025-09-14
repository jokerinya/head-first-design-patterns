namespace HomeTheater;

public class DvdPlayer
{
    private const string name = "Dvd player";

    public void On() => Console.WriteLine($"{name} is on");

    public void Off() => Console.WriteLine($"{name} is off");

    public void SetSoundTo(int num) => Console.WriteLine($"{name} sound set to {num}");
}
