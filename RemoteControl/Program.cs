
using RemoteControl;

var remoteloader = new RemoteLoader();

var remoteControl = remoteloader.SetupRemoteControl();

Console.WriteLine("Remote control thing");

var livingRoom = new Light();
remoteControl.SetCommand(0, new LightOnCommand(livingRoom), new LightOffCommand(livingRoom));

while (true)
{
    Console.Write(">> ");
    var input =  Console.ReadLine();
    if (input == "exit")
    {
        break;
    }
    if (input == "on")
    {
        remoteControl.OnButtonPushed(0);
    }
    else if (input == "off")
    {
        remoteControl.OffButtonPushed(0);
    }
}