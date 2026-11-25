namespace RemoteControl;

public class RemoteControl
{
    private ICommand[] onCommands;
    private ICommand[] offCommands;

    public RemoteControl(int capacity)
    {
        onCommands = new ICommand[capacity];
        offCommands = new ICommand[capacity];
    }

    public void SetCommand(int slot, ICommand on, ICommand off)
    {
        onCommands[slot] = on;
        offCommands[slot] = off;
    }

    public void OnButtonPushed(int slot)
    {
        onCommands[slot].Execute();
    }

    public void OffButtonPushed(int slot)
    {
        offCommands[slot].Execute();
    }
}