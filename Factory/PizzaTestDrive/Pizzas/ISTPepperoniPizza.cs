using PizzaTestDrive.Ingredients;

namespace PizzaTestDrive.Pizzas;

public class ISTPepperoniPizza(IPizzaIngredientFactory ingredientFactory)
    : PepperoniPizza(ingredientFactory)
{
    protected override string Name { get; } = "Istanbul Pepperoni Pizza";
}
