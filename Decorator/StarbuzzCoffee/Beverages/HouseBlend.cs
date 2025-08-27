namespace StarbuzzCoffee.Beverages;

public class HouseBlend : Beverage
{
    public HouseBlend()
    {
        Description = "House Blend";
    }

    public override double Cost()
    {
        return .89;
    }
}
