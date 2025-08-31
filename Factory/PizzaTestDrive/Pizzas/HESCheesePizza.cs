using PizzaTestDrive.Ingredients;

namespace PizzaTestDrive.Pizzas;

public class HESCheesePizza(IPizzaIngredientFactory ingredientFactory)
    : CheesePizza(ingredientFactory)
{
    protected override string Name { get; } = "Helsinki Cheese Pizza";
}
