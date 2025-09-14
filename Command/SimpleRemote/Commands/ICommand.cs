namespace SimpleRemote.Commands;

public interface ICommand
{
    public void Execute();
    public void UnDo();
}
