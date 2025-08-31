namespace PizzaTestDrive.Ingredients;

// Abstract Factory, usually used with factory methods like below
public interface IPizzaIngredientFactory
{
    // Factory Method
    public Dough CreateDough();

    // Factory Method
    public Cheese CreateCheese();

    // Factory Method
    public Sauce CreateSauce();
}
