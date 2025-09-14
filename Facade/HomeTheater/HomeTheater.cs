namespace HomeTheater;

internal class HomeTheater
{
    public static void Main(string[] args)
    {
        var dvdPlayer = new DvdPlayer();
        var theaterLights = new TheaterLights();
        var remote = new RemoteControl(dvdPlayer, theaterLights);
        remote.WatchMovie();
        Console.WriteLine("===== Movie watched =====");
        remote.EndMovie();
    }
}
