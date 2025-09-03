namespace Chocoholic;

public class ChocolateSingletonThreadSafe
{
    public bool IsEmpty { get; private set; }

    public bool IsBoiled { get; private set; }

    private static ChocolateSingletonThreadSafe? _instance;

    private static readonly object Lock = new object();

    private ChocolateSingletonThreadSafe()
    {
        IsEmpty = true;
        IsBoiled = false;
        Console.WriteLine("ChocolateSingletonThreadSafe constructor called");
    }

    public static ChocolateSingletonThreadSafe GetInstance()
    {
        if (_instance != null)
        {
            return _instance;
        }
        lock (Lock)
        {
            _instance ??= new ChocolateSingletonThreadSafe();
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
