using WeatherWithBuiltIn.Observable;

namespace WeatherWithBuiltIn.Displays;

public class CurrentConditionsDisplay : IObserver<WeatherDataDto>
{
    private float _temperature;
    private float _humidity;
    private IDisposable? _unsubscriber;

    public void Subscribe(IObservable<WeatherDataDto> provider)
    {
        _unsubscriber = provider.Subscribe(this);
    }

    public void Unsubscribe()
    {
        _unsubscriber?.Dispose();
    }

    public void OnCompleted()
    {
        Console.WriteLine("CurrentConditionsDisplay: Last values reached, no implementation");
    }

    public void OnError(Exception error)
    {
        Console.WriteLine("Error happened cannot get the updated values: " + error.Message);
    }

    public void OnNext(WeatherDataDto value)
    {
        _temperature = value.Temperature;
        _humidity = value.Humidity;
        Display();
    }

    private void Display()
    {
        Console.WriteLine(
            $"Current conditions: {_temperature} F degrees and {_humidity}% humidity"
        );
    }
}
