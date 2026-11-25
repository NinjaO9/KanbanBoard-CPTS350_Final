namespace RemoteControl;

public class RemoteLoader
{
    public RemoteControl SetupRemoteControl()
    {
        var light = new Light();
        var onCommand = new LightOnCommand(light);
        var offCommand = new LightOffCommand(light);
        
        var remoteControl = new RemoteControl(7);
        
        remoteControl.SetCommand(0, onCommand,  offCommand);
        
        return remoteControl;
    }
}