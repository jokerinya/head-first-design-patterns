using SimpleRemote.Commands;

namespace SimpleRemote;

public class SimpleRemoteControl
{
    private ICommand? _command;

    public void SetCommand(ICommand slot)
    {
        _command = slot;
    }

    public void ButtonWasPressed()
    {
        _command?.Execute();
    }
}
