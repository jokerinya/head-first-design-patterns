namespace WeatherWithBuiltIn.Observable;

internal sealed class Unsubscriber<TWeatherDataDto>(
    ISet<IObserver<TWeatherDataDto>> observers,
    IObserver<TWeatherDataDto> observer
) : IDisposable
{
    public void Dispose()
    {
        observers.Remove(observer);
    }
}
