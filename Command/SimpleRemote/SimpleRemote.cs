using SimpleRemote.Commands;
using SimpleRemote.HomeStuff;

namespace SimpleRemote;

internal static class SimpleRemote // Client
{
    private static void Main(string[] args)
    {
        Console.WriteLine(
            "\n\n============================ SIMPLE ON SLOT =========================================="
        );
        WithOneSlot();
        Console.WriteLine(
            "\n\n============================ SIMPLE ON OFF ==========================================="
        );
        WithOnOff();
        Console.WriteLine(
            "\n\n============================ WITH SIMPLE UNDO ========================================"
        );
        WithUndo();
        Console.WriteLine(
            "\n\n============================ WITH ONE STEP UNDO ======================================"
        );
        WithOneStepStateManagement();
        Console.WriteLine(
            "\n\n============================ PARTY MODE =============================================="
        );
        PartyMode();
    }

    private static void PartyMode()
    {
        var control = new SimpleRemoteControlWithUndo();

        var livingRoomLight = new Light("Living Room");
        var stereo = new Stereo("Living Room");

        var livingRoomLightOnCommand = new LightOnCommand(livingRoomLight);
        var livingRoomLightOffCommand = new LightOffCommand(livingRoomLight);
        var stereoOnWithCdCommand = new StereoOnWithCdCommand(stereo);
        var stereoOffCommand = new StereoOffCommand(stereo);

        var partyOn = new List<ICommand> { livingRoomLightOnCommand, stereoOnWithCdCommand };
        var partyOff = new List<ICommand> { livingRoomLightOffCommand, stereoOffCommand };

        var partyOnCommand = new MacroCommand(partyOn);
        var partyOffCommand = new MacroCommand(partyOff);

        control.SetCommand(0, partyOnCommand, partyOffCommand);
        Console.WriteLine(control);

        control.OnButtonWasPressed(0);
        control.OffButtonWasPressed(0);
        control.UndoButtonWasPressed();
        control.OffButtonWasPressed(0);
    }

    private static void WithOneStepStateManagement()
    {
        var control = new SimpleRemoteControlWithUndo();

        var ceilingFan = new CeilingFan("Living Room");

        var ceilingFanHighCommand = new CeilingFanHighCommand(ceilingFan);
        var ceilingFanMediumCommand = new CeilingFanMediumCommand(ceilingFan);
        var ceilingFanOffCommand = new CeilingFanOffCommand(ceilingFan);

        control.SetCommand(0, ceilingFanMediumCommand, ceilingFanOffCommand);
        control.SetCommand(1, ceilingFanHighCommand, ceilingFanOffCommand);

        control.OnButtonWasPressed(0);
        control.OffButtonWasPressed(0);
        Console.WriteLine(control);
        control.UndoButtonWasPressed();

        control.OnButtonWasPressed(1);
        Console.WriteLine(control);
        control.UndoButtonWasPressed();
    }

    private static void WithOneSlot()
    {
        var remote = new SimpleRemoteControl(); // Invoker

        // Light
        var light = new Light(); // Receiver
        var lightOnCommand = new LightOnCommand(light); // Command

        // GarageDoor
        var garageDoor = new GarageDoor(new Light());
        var garageDoorOpenCommand = new GarageDoorUpCommand(garageDoor);

        // Invoking: Light
        remote.SetCommand(lightOnCommand);
        remote.ButtonWasPressed();
        // Invoking: GarageDoor
        remote.SetCommand(garageDoorOpenCommand);
        remote.ButtonWasPressed();
    }

    private static void WithOnOff()
    {
        var control = new SimpleRemoteControlOnOff();

        var livingRoomLight = new Light("Living Room");
        var kitchenLight = new Light("Kitchen");
        var ceilingFan = new CeilingFan("Living Room");
        var garageDoor = new GarageDoor();
        var stereo = new Stereo("Living Room");

        var livingRoomligthOnCommand = new LightOnCommand(livingRoomLight);
        var livingRoomligthOffCommand = new LightOffCommand(livingRoomLight);
        var kitchenLigthOnCommand = new LightOnCommand(kitchenLight);
        var kitchenLigthOffCommand = new LightOffCommand(kitchenLight);

        var ceilingFanOnCommand = new CeilingFanOnCommand(ceilingFan);
        var ceilingFanOffCommand = new CeilingFanOffCommand(ceilingFan);

        var garageDoorOpenCommand = new GarageDoorUpCommand(garageDoor);
        var garageDoorCloseCommand = new GarageDoorDownCommand(garageDoor);

        var stereoOnWithCDCommand = new StereoOnWithCdCommand(stereo);
        var stereoOffCommand = new StereoOffCommand(stereo);

        control.SetCommand(0, livingRoomligthOnCommand, livingRoomligthOffCommand);
        control.SetCommand(1, kitchenLigthOnCommand, kitchenLigthOffCommand);
        control.SetCommand(2, ceilingFanOnCommand, ceilingFanOffCommand);
        control.SetCommand(3, stereoOnWithCDCommand, stereoOffCommand);

        Console.WriteLine(control);

        control.OnButtonWasPressed(0);
        control.OffButtonWasPressed(0);
        control.OnButtonWasPressed(1);
        control.OffButtonWasPressed(1);
        control.OnButtonWasPressed(2);
        control.OffButtonWasPressed(2);
        control.OnButtonWasPressed(3);
        control.OffButtonWasPressed(3);
    }

    private static void WithUndo()
    {
        var control = new SimpleRemoteControlWithUndo();

        var livingRoomLight = new Light("Living Room");

        var livingRoomligthOnCommand = new LightOnCommand(livingRoomLight);
        var livingRoomligthOffCommand = new LightOffCommand(livingRoomLight);

        control.SetCommand(0, livingRoomligthOnCommand, livingRoomligthOffCommand);

        control.OnButtonWasPressed(0);
        control.OffButtonWasPressed(0);
        Console.WriteLine(control);
        control.UndoButtonWasPressed();
        control.OffButtonWasPressed(0);
        control.OnButtonWasPressed(0);
        Console.WriteLine(control);
        control.UndoButtonWasPressed();
    }
}
