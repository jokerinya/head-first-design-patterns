using SimpleRemote.HomeStuff;

namespace SimpleRemote.Commands;

public class MacroCommand(List<ICommand> commands) : ICommand
{
    public void Execute()
    {
        foreach (var command in commands)
        {
            command.Execute();
        }
    }

    public void UnDo()
    {
        foreach (var command in commands)
        {
            command.UnDo();
        }
    }
}
