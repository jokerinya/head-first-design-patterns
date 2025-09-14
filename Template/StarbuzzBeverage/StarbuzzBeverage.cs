using StarbuzzBeverage.DuckSorting;

namespace StarbuzzBeverage;

internal class StarbuzzBeverage
{
    static void Main(string[] args)
    {
        var coffee = new Coffee();
        coffee.PrepareRecipe();
        Console.WriteLine("=== TEA WITH CONDIMENTS ===");
        var tea = new Tea();
        tea.PrepareRecipe();

        Console.WriteLine("=== DUCK SORTING ===");
        Duck[] ducks =
        [
            new Duck("Daffy", 8),
            new Duck("Fany", 4),
            new Duck("Alice", 6),
            new Duck("Kimble", 10),
            new Duck("John", 4),
        ];
        Console.WriteLine("*** Before sorting");
        WriteToConsole(ducks);
        Array.Sort(ducks);
        Console.WriteLine("*** After sorting");
        WriteToConsole(ducks);
    }

    private static void WriteToConsole(Duck[] ducks)
    {
        foreach (var duck in ducks)
        {
            Console.WriteLine(duck);
        }
    }
}
