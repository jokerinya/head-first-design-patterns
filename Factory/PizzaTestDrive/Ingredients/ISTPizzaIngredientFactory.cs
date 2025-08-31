namespace PizzaTestDrive.Ingredients;

// Concrete Factory
public class ISTPizzaIngredientFactory : IPizzaIngredientFactory
{
    public Dough CreateDough()
    {
        return new ThinCrashDough();
    }

    public Cheese CreateCheese()
    {
        return new MozzarellaCheese();
    }

    public Sauce CreateSauce()
    {
        return new TomatoSauce();
    }
}
