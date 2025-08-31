using PizzaTestDrive.Ingredients;

namespace PizzaTestDrive.Pizzas;

public abstract class CheesePizza(IPizzaIngredientFactory ingredientFactory) : Pizza
{
    public override void Prepare()
    {
        Console.WriteLine($"Preparing Cheese Pizza: {Name}");
        Dough = ingredientFactory.CreateDough();
        Cheese = ingredientFactory.CreateCheese();
        Sauce = ingredientFactory.CreateSauce();
    }
}
