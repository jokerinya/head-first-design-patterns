using SimpleRemote.HomeStuff;

namespace SimpleRemote.Commands;

public class LightOnCommand(Light light) : ICommand
{
    public void Execute()
    {
        light.On();
    }

    public void UnDo()
    {
        light.Off();
    }
}
