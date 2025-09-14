namespace SimpleRemote.HomeStuff;

public class Stereo(string? name = "")
{
    public void On() => Console.WriteLine($"{name} stereo is on");

    public void Off() => Console.WriteLine($"{name} stereo is off");

    public void SetCd() => Console.WriteLine($"{name} stereo CD set");

    public void SetDvd() => Console.WriteLine($"{name} stereo DVD set");

    public void SetRadio() => Console.WriteLine($"{name} stereo Radio is on");

    public void SetVolume(int i) => Console.WriteLine($"{name} stereo volume set to {i}");
}
