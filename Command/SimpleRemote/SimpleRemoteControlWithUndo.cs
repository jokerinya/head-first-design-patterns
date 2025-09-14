using System.Text;
using SimpleRemote.Commands;

namespace SimpleRemote;

public class SimpleRemoteControlWithUndo
{
    private const int SlotCapacity = 7;
    private readonly ICommand[] _onCommands = new ICommand[SlotCapacity];
    private readonly ICommand[] _offCommands = new ICommand[SlotCapacity];
    private ICommand _undoCommand = new NoCommand();

    public SimpleRemoteControlWithUndo()
    {
        for (int i = 0; i < SlotCapacity; i++)
        {
            _onCommands[i] = new NoCommand();
            _offCommands[i] = new NoCommand();
        }
    }

    public void SetCommand(int index, ICommand onCommand, ICommand offCommand)
    {
        if (index is < 0 or >= SlotCapacity)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
        _onCommands[index] = onCommand;
        _offCommands[index] = offCommand;
    }

    public void OnButtonWasPressed(int slotIndex)
    {
        _onCommands[slotIndex].Execute();
        _undoCommand = _onCommands[slotIndex];
    }

    public void OffButtonWasPressed(int slotIndex)
    {
        _offCommands[slotIndex].Execute();
        _undoCommand = _onCommands[slotIndex];
    }

    public void UndoButtonWasPressed()
    {
        _undoCommand.Execute();
    }

    public override string ToString()
    {
        var res = new StringBuilder("\n------ Remote Control With Undo ------\n");
        for (int i = 0; i < SlotCapacity; i++)
        {
            res.Append(
                $"[slot {i + 1}]: {_onCommands[i].GetType().FullName}\t{_offCommands[i].GetType().FullName}\n"
            );
        }

        res.Append($"[undo]: {_undoCommand.GetType().FullName}\n");
        return res.ToString();
    }
}
