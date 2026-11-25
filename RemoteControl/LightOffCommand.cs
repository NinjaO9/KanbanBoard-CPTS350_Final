namespace RemoteControl;

public class LightOffCommand : ICommand
{
    private readonly Light _light;

    public LightOffCommand(Light light)
    {
        this._light = light;
    }
    
    public void Execute()
    {
        this._light.TurnOff();
    }
}