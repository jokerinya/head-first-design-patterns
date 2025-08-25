using WeatherWithBuiltIn.Displays;
using WeatherWithBuiltIn.Observable;

namespace WeatherWithBuiltIn;

internal static class WeatherWithBuiltIn
{
    private static void Main(string[] args)
    {
        var weatherData = new WeatherData();
        var currentConditionsDisplay = new CurrentConditionsDisplay();
        var statisticsDisplay = new StatisticsDisplay();
        currentConditionsDisplay.Subscribe(weatherData);
        statisticsDisplay.Subscribe(weatherData);

        weatherData.SetMeasurements(80, 65, 30.4f);
        weatherData.SetMeasurements(82, 70, 29.2f);
        weatherData.SetMeasurements(78, 90, 29.2f);
        weatherData.LastDataReceived();
    }
}
