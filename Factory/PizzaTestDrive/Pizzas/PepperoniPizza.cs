using PizzaTestDrive.Ingredients;

namespace PizzaTestDrive.Pizzas;

public abstract class PepperoniPizza(IPizzaIngredientFactory ingredientFactory) : Pizza
{
    public override void Prepare()
    {
        Console.WriteLine($"Preparing Pepperoni Pizza: {Name}");
        Dough = ingredientFactory.CreateDough();
        Cheese = ingredientFactory.CreateCheese();
        Sauce = ingredientFactory.CreateSauce();
    }
}
