namespace Chocoholic;

public class ChocolateSingleton
{
    public bool IsEmpty { get; private set; }

    public bool IsBoiled { get; private set; }

    private static ChocolateSingleton? _instance;

    private ChocolateSingleton()
    {
        IsEmpty = true;
        IsBoiled = false;
        Console.WriteLine("ChocolateSingleton constructor called");
    }

    public static ChocolateSingleton GetInstance()
    {
        if (_instance == null)
        {
            _instance = new ChocolateSingleton();
        }
        return _instance;
    }

    public void Fill()
    {
        if (IsEmpty)
        {
            IsEmpty = false;
            IsBoiled = false;
        }
    }

    public void Drain()
    {
        if (!IsEmpty && IsBoiled)
        {
            IsEmpty = true;
        }
    }

    public void Boil()
    {
        if (!IsEmpty && !IsBoiled)
        {
            IsBoiled = true;
        }
    }
}
