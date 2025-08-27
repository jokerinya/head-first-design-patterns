using StarbuzzCoffee.Beverages;

namespace StarbuzzCoffee.Condiments;

public class Soy : CondimentDecorator
{
    private readonly Beverage _beverage;

    public Soy(Beverage beverage)
    {
        _beverage = beverage;
        Description = beverage.Description + ", Soy";
    }

    public override double Cost()
    {
        return _beverage.Cost() + .15;
    }
}
