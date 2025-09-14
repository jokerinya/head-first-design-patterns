namespace SimpleRemote.Commands;

// Null Object
public class NoCommand : ICommand
{
    public void Execute() { }

    public void UnDo() { }
}
