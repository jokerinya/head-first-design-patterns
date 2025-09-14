namespace DuckAndTurkey;

public class Duck : IDuck
{
    public void Quack()
    {
        Console.WriteLine("Quack");
    }

    public void Fly()
    {
        Console.WriteLine("Fly");
    }
}