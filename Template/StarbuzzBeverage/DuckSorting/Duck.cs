namespace StarbuzzBeverage.DuckSorting;

public class Duck : IComparable<Duck>
{
    public string Name { get; private set; }
    public int Weight { get; private set; }

    public Duck(string name, int weight)
    {
        Name = name;
        Weight = weight;
    }

    public int CompareTo(Duck? other)
    {
        if (Weight > other?.Weight)
        {
            return 1;
        }
        if (Weight < other?.Weight)
        {
            return -1;
        }
        return 0;
    }

    public override string ToString() => $"{Name}, {Weight}";
}
