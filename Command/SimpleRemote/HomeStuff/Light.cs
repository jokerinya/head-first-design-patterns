namespace SimpleRemote.HomeStuff;

public class Light(string name = "")
{
    private bool _isOn = false;

    public void On()
    {
        _isOn = true;
        WriteToConsole();
    }

    public void Off()
    {
        _isOn = false;
        WriteToConsole();
    }

    private void WriteToConsole()
    {
        var text = _isOn ? "ON" : "OFF";
        Console.WriteLine($"{name} light: {text}");
    }
}
