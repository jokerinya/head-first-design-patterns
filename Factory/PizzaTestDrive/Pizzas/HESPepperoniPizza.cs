using PizzaTestDrive.Ingredients;

namespace PizzaTestDrive.Pizzas;

public class HESPepperoniPizza(IPizzaIngredientFactory ingredientFactory)
    : PepperoniPizza(ingredientFactory)
{
    protected override string Name { get; } = "Helsinki Pepperoni Pizza";
}
