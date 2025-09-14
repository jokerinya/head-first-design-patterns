namespace DuckAndTurkey;

internal class DuckAndTurkey
{
    public static void Main(string[] args)
    {
        var duck = new Duck();
        var turkey = new Turkey();
        Console.WriteLine("Duck can be called with MakeSoundAndFlyMethod");
        MakeSoundAndFly(duck);
        Console.WriteLine("We need an adapter to use MakeSoundAndFlyMethod");
        var turkeyAdapter = new TurkeyAdapter(turkey);
        MakeSoundAndFly(turkeyAdapter);
    }

    private static void MakeSoundAndFly(IDuck duck)
    {
        duck.Quack();
        duck.Fly();
    }
}
