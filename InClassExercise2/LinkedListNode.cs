namespace InClassExercise2;

public class LinkedListNode
{
    public int Data { get; set; }

    public LinkedListNode? Next { get; set; }

    // Constructor
    public LinkedListNode(int data)
    {
        Data = data;
        Next = null;
    }
}