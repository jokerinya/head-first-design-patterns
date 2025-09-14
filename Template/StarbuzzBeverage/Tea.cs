namespace StarbuzzBeverage;

public class Tea : CaffeineBeverage
{
    public override void Brew()
    {
        Console.WriteLine("Adding tea bug to cup and waiting");
    }

    public override void AddCondiments()
    {
        Console.WriteLine("Adding lemon to cup");
    }

    public override bool CustomerWantsCondiments()
    {
        Console.WriteLine("Do you want lemon to your tea? Y/N");
        var userInput = Console.ReadLine();
        return (bool)userInput?.ToLower().StartsWith('y');
    }
}
