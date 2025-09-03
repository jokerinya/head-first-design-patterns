namespace Chocoholic;

public class ChocolateSingletonThreadSafeWithLazy
{
    public bool IsEmpty { get; private set; }

    public bool IsBoiled { get; private set; }

    private static readonly Lazy<ChocolateSingletonThreadSafeWithLazy> Instance =
        new Lazy<ChocolateSingletonThreadSafeWithLazy>(
            () => new ChocolateSingletonThreadSafeWithLazy()
        );

    private ChocolateSingletonThreadSafeWithLazy()
    {
        IsEmpty = true;
        IsBoiled = false;
        Console.WriteLine("ChocolateSingletonThreadSafeWithLazy constructor called");
    }

    public static ChocolateSingletonThreadSafeWithLazy GetInstance() => Instance.Value;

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
