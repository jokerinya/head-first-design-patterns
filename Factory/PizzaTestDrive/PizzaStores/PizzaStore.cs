using PizzaTestDrive.Pizzas;

namespace PizzaTestDrive.PizzaStores;

public abstract class PizzaStore
{
    // Factory Method
    protected abstract Pizza CreatePizza(string type);

    public Pizza OrderPizza(string type)
    {
        var pizza = CreatePizza(type);
        pizza.Prepare();
        pizza.Bake();
        pizza.Cut();
        pizza.Box();
        return pizza;
    }
}
