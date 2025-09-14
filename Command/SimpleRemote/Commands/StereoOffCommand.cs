using SimpleRemote.HomeStuff;

namespace SimpleRemote.Commands;

public class StereoOffCommand(Stereo stereo) : ICommand
{
    public void Execute()
    {
        stereo.Off();
    }

    public void UnDo()
    {
        stereo.On();
    }
}
