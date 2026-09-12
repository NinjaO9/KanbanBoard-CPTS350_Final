namespace InClassExercise2;

using System;

public class BasicMessage
{

    public enum WriteMode
    {
        ToConsole,
        ToFile
    }
    // Field
    private string message;

    // Property
    public string Message
    {
        get { return message; }
        set { message = value; }
    }

    // Default constructor
    public BasicMessage()
    {
        message = "";
    }

    // Constructor with one parameter
    public BasicMessage(string message)
    {
        this.message = message;
    }

    // ShowMessage method
    public void ShowMessage(WriteMode mode =  WriteMode.ToConsole)
    {
        if (mode == WriteMode.ToConsole) Console.WriteLine(message);
        else if (mode == WriteMode.ToFile)
        {
            using StreamWriter sWriter = new StreamWriter("myFirstFile.txt");
            sWriter.WriteLine(Message);
        }
    }
}