using PizzaTestDrive.Pizzas;
using PizzaTestDrive.PizzaStores;

namespace PizzaTestDrive;

internal static class PizzaTestDrive
{
    /*
     * Factory :
     *  - Factory Method (Let the subclasses decide which class to initiate),
     *  - Abstract Factory (Families of dependent or related objects)
     * Encapsulate object creation and decouple your code from concrete types.
     */

    private static void Main(string[] args)
    {
        var helsinkiPizzaStore = new HESPizzaStore();
        var helsinkiPizza = helsinkiPizzaStore.OrderPizza("cheese");
        WriteToConsole(helsinkiPizza);

        var istanbulPizzaStore = new ISTPizzaStore();
        var istanbulPizza = istanbulPizzaStore.OrderPizza("cheese");
        WriteToConsole(istanbulPizza);
    }

    private static void WriteToConsole(Pizza pizza)
    {
        Console.WriteLine("=====Delivered Pizza Details=====");
        Console.WriteLine(pizza);
    }
}
