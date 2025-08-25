using Weather.Observable;

namespace Weather.Displays;

public class StatisticsDisplay : IObserver, IDisplayElement
{
    private float _min = float.MaxValue;
    private float _max = float.MinValue;
    private float _avg;

    private ISubject _weatherData;

    public StatisticsDisplay(ISubject weatherData)
    {
        _weatherData = weatherData;
        weatherData.RegisterObserver(this);
    }

    public void Display()
    {
        Console.WriteLine($"Avg/Max/Min temperature = {_avg}/{_max}/{_min}");
    }

    public void Update(float temperature, float humidity, float pressure)
    {
        if (temperature <= _min)
        {
            _min = temperature;
        }

        if (temperature >= _max)
        {
            _max = temperature;
        }

        _avg = (_max + _min) / 2;
        Display();
    }
}
