namespace WeatherWithBuiltIn.Observable;

public class WeatherData : IObservable<WeatherDataDto>
{
    // Keep your observers here
    private HashSet<IObserver<WeatherDataDto>> Observers { get; } = new();

    // We need a IDisposable class, so we have created Unsubscriber<WeatherDataDto>
    public IDisposable Subscribe(IObserver<WeatherDataDto> observer)
    {
        Observers.Add(observer);
        return new Unsubscriber<WeatherDataDto>(Observers, observer);
    }

    private void NotifyObservers(WeatherDataDto dto)
    {
        foreach (var observer in Observers)
        {
            observer.OnNext(dto);
        }
    }

    public void SetMeasurements(float temperature, float humidity, float pressure)
    {
        NotifyObservers(new WeatherDataDto(temperature, humidity, pressure));
    }

    public void LastDataReceived()
    {
        foreach (var observer in Observers)
        {
            observer.OnCompleted();
        }
    }
}
