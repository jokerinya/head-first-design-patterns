namespace StarbuzzBeverage;

public abstract class CaffeineBeverage
{
    public virtual bool CustomerWantsCondiments() => false;

    public void PrepareRecipe()
    {
        BoilWater();
        Brew();
        PourInCup();
        if (CustomerWantsCondiments())
        {
            AddCondiments();
        }
    }

    private void PourInCup()
    {
        Console.WriteLine("Pouring in cup");
    }

    private void BoilWater()
    {
        Console.WriteLine("Boiling water");
    }

    public abstract void Brew();
    public abstract void AddCondiments();
}
