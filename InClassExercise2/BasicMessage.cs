namespace InClassExercise2;

using System;

public class BasicMessage
{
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
    public void ShowMessage()
    {
        Console.WriteLine(message);
    }
}