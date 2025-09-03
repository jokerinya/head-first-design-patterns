namespace Chocoholic;

internal static class Chocoholic
{
    private static void Main(string[] args)
    {
        int[] nums = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];

        ChocolateSingleton chocolateSingleton;
        ChocolateSingletonThreadSafe chocolateSingletonThreadSafe;
        ChocolateSingletonThreadSafeWithLazy chocolateSingletonThreadSafeWithLazy;

        Parallel.ForEach(
            nums,
            number =>
            {
                chocolateSingleton = ChocolateSingleton.GetInstance(); // Multiple instance initiation
                chocolateSingletonThreadSafe = ChocolateSingletonThreadSafe.GetInstance(); // Once
                chocolateSingletonThreadSafeWithLazy =
                    ChocolateSingletonThreadSafeWithLazy.GetInstance(); // Once
            }
        );
    }
}
