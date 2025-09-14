namespace DuckAndTurkey;

public class Turkey : ITurkey
{
    public void Gobble()
    {
        Console.WriteLine("Gobble");
    }

    public void Fly()
    {
        Console.WriteLine("Fly");
    }
}