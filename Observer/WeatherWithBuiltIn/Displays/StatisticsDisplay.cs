using WeatherWithBuiltIn.Observable;

namespace WeatherWithBuiltIn.Displays;

public class StatisticsDisplay : IObserver<WeatherDataDto>
{
    private float _min = float.MaxValue;
    private float _max = float.MinValue;
    private float _avg;
    private IDisposable? _unsubscriber;

    public void Subscribe(IObservable<WeatherDataDto> provider)
    {
        _unsubscriber = provider.Subscribe(this);
    }

    public void Unsubscribe()
    {
        _unsubscriber?.Dispose();
    }

    public void OnNext(WeatherDataDto value)
    {
        if (value.Temperature <= _min)
        {
            _min = value.Temperature;
        }

        if (value.Temperature >= _max)
        {
            _max = value.Temperature;
        }

        _avg = (_max + _min) / 2;
        Display();
    }

    public void OnError(Exception error)
    {
        Console.WriteLine("Error happened cannot get the updated values: " + error.Message);
    }

    public void OnCompleted()
    {
        Console.WriteLine("StatisticsDisplay: Last values reached, no implementation");
    }

    private void Display()
    {
        Console.WriteLine($"Avg/Max/Min temperature = {_avg}/{_max}/{_min}");
    }
}
