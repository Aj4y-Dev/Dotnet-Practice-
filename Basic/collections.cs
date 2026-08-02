using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Contact Book
        Dictionary<string, string> contacts = new Dictionary<string, string>();

        contacts["Ram"] = "9800000001";
        contacts["Sita"] = "9800000002";

        contacts.Remove("Sita");

        if (contacts.ContainsKey("Ram"))
        {
            Console.WriteLine("Ram's number: " + contacts["Ram"]);
        }

        // Ticket Queue System
        Queue<string> tickets = new Queue<string>();

        tickets.Enqueue("Ticket#101");
        tickets.Enqueue("Ticket#102");
        tickets.Enqueue("Ticket#103");

        Console.WriteLine("Serving: " + tickets.Dequeue());

        Console.WriteLine("Next in queue: " + tickets.Peek());

        Console.WriteLine("Remaining tickets: " + tickets.Count);
    }
}