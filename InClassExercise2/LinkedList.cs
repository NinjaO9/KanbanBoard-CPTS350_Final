namespace InClassExercise2;

using System;

public class LinkedList
{
    private LinkedListNode? head;

    public LinkedList()
    {
        head = null;
    }

    // Add a positive integer to the list
    public void Add(int value)
    {
        // Only positive integers are allowed
        if (value <= 0)
        {
            Console.WriteLine("Only positive integers can be added.");
            return;
        }

        LinkedListNode newNode = new LinkedListNode(value);

        // If the list is empty
        if (head == null)
        {
            head = newNode;
        }
        else
        {
            // Find the last node
            LinkedListNode current = head;

            while (current.Next != null)
            {
                current = current.Next;
            }

            // Add the new node at the end
            current.Next = newNode;
        }
    }

    // Optional method to display the linked list
    public void ShowList()
    {
        LinkedListNode? current = head;

        while (current != null)
        {
            Console.WriteLine(current.Data);
            current = current.Next;
        }
    }
}