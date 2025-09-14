using SimpleRemote.HomeStuff;

namespace SimpleRemote.Commands;

public class CeilingFanMediumCommand(CeilingFan ceilingFan) : ICommand
{
    private int _prev;

    public void Execute()
    {
        _prev = ceilingFan.Speed;
        ceilingFan.Medium();
    }

    public void UnDo()
    {
        switch (_prev)
        {
            case CeilingFan.HIGH:
                ceilingFan.High();
                break;
            case CeilingFan.MEDIUM:
                ceilingFan.Medium();
                break;
            case CeilingFan.LOW:
                ceilingFan.Low();
                break;
            case CeilingFan.OFF:
                ceilingFan.Off();
                break;
        }
    }
}
