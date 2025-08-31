namespace PizzaTestDrive.Ingredients;

// Concreate Factory
public class HESPizzaIngredientFactory : IPizzaIngredientFactory
{
    public Dough CreateDough()
    {
        return new ThickDough();
    }

    public Cheese CreateCheese()
    {
        return new ReggianoCheese();
    }

    public Sauce CreateSauce()
    {
        return new MarianaSauce();
    }
}
