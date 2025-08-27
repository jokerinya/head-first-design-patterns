using StarbuzzCoffee.Beverages;

namespace StarbuzzCoffee.Condiments;

public class Whip : CondimentDecorator
{
    private readonly Beverage _beverage;

    public Whip(Beverage beverage)
    {
        _beverage = beverage;
        Description = beverage.Description + ", Whip";
    }

    public override double Cost()
    {
        return _beverage.Cost() + .10;
    }
}
