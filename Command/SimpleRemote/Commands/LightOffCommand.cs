using SimpleRemote.HomeStuff;

namespace SimpleRemote.Commands;

public class LightOffCommand(Light light) : ICommand
{
    public void Execute()
    {
        light.Off();
    }

    public void UnDo()
    {
        light.On();
    }
}
