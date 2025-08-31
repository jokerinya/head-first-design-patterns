using PizzaTestDrive.Ingredients;

namespace PizzaTestDrive.Pizzas;

public class ISTCheesePizza(IPizzaIngredientFactory ingredientFactory)
    : CheesePizza(ingredientFactory)
{
    protected override string Name { get; } = "Istanbul Cheese Pizza";
}
