using StarbuzzCoffee.Beverages;

namespace StarbuzzCoffee.Condiments;

public class Mocha : CondimentDecorator
{
    private readonly Beverage _beverage;

    public Mocha(Beverage beverage)
    {
        _beverage = beverage;
        Description = beverage.Description + ", Mocha";
    }

    public override double Cost()
    {
        return _beverage.Cost() + .20;
    }
}
