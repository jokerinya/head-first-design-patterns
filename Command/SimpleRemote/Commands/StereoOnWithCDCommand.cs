using SimpleRemote.HomeStuff;

namespace SimpleRemote.Commands;

public class StereoOnWithCdCommand(Stereo stereo) : ICommand
{
    public void Execute()
    {
        stereo.On();
        stereo.SetCd();
        stereo.SetVolume(11);
    }

    public void UnDo()
    {
        stereo.Off();
    }
}
