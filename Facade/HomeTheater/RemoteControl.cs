namespace HomeTheater;

public class RemoteControl(DvdPlayer dvdPlayer, TheaterLights theaterLights)
{
    public void WatchMovie()
    {
        dvdPlayer.On();
        theaterLights.Off();
        dvdPlayer.SetSoundTo(11);
    }

    public void EndMovie()
    {
        dvdPlayer.Off();
        theaterLights.Off();
    }
}
