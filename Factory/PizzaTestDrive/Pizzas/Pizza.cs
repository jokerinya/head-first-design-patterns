using System.Text;
using PizzaTestDrive.Ingredients;

namespace PizzaTestDrive.Pizzas;

public abstract class Pizza
{
    protected abstract string Name { get; }
    public Dough Dough { get; set; }
    public Cheese Cheese { get; set; }
    public Sauce Sauce { get; set; }

    public abstract void Prepare();

    public void Bake() => Console.WriteLine("Bake pizza for 30 minutes");

    public void Cut() => Console.WriteLine("Cut pizza to slices");

    public void Box() => Console.WriteLine("Box pizza");

    public override string ToString()
    {
        var res =
            $"Name is {Name}:\n\t- Dough is {Dough.Name},\n\t- Cheese is {Cheese.Name},\n\t- Sauce is {Sauce.Name}";
        return res;
    }
}
