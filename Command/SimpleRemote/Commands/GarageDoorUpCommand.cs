using SimpleRemote.HomeStuff;

namespace SimpleRemote.Commands;

public class GarageDoorUpCommand(GarageDoor garageDoor) : ICommand
{
    public void Execute()
    {
        garageDoor.Up();
    }

    public void UnDo()
    {
        garageDoor.Down();
    }
}
