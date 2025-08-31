using PizzaTestDrive.Ingredients;
using PizzaTestDrive.Pizzas;

namespace PizzaTestDrive.PizzaStores;

public class HESPizzaStore : PizzaStore
{
    private readonly IPizzaIngredientFactory _ingredientFactory = new HESPizzaIngredientFactory();

    // Factory Method
    protected override Pizza CreatePizza(string type)
    {
        return type switch
        {
            "cheese" => new HESCheesePizza(_ingredientFactory),
            "pepperoni" => new HESPepperoniPizza(_ingredientFactory),
            _ => throw new NotImplementedException(),
        };
    }
}
