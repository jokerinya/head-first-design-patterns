using PizzaTestDrive.Ingredients;
using PizzaTestDrive.Pizzas;

namespace PizzaTestDrive.PizzaStores;

public class ISTPizzaStore : PizzaStore
{
    private readonly IPizzaIngredientFactory _ingredientFactory = new ISTPizzaIngredientFactory();

    // Factory Method
    protected override Pizza CreatePizza(string type)
    {
        return type switch
        {
            "cheese" => new ISTCheesePizza(_ingredientFactory),
            "pepperoni" => new ISTPepperoniPizza(_ingredientFactory),
            _ => throw new NotImplementedException(),
        };
    }
}
