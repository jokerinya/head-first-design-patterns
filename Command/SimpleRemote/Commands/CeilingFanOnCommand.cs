using SimpleRemote.HomeStuff;

namespace SimpleRemote.Commands;

public class CeilingFanOnCommand(CeilingFan ceilingFan) : ICommand
{
    public void Execute()
    {
        ceilingFan.On();
    }

    public void UnDo()
    {
        ceilingFan.Off();
    }
}
