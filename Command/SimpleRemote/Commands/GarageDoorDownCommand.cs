using SimpleRemote.HomeStuff;

namespace SimpleRemote.Commands;

public class GarageDoorDownCommand(GarageDoor garageDoor) : ICommand
{
    public void Execute()
    {
        garageDoor.Down();
    }

    public void UnDo()
    {
        garageDoor.Up();
    }
}
