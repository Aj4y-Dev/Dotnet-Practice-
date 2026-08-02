using System;

class Pair<T1, T2>
{
    public T1 First;
    public T2 Second;

    public Pair(T1 first, T2 second)
    {
        First = first;
        Second = second;
    }

    public void Display()
    {
        Console.WriteLine($"({First}, {Second})");
    }
}

class Utility
{
    public static T FindMax<T>(T a, T b) where T : IComparable<T>
    {
        return a.CompareTo(b) > 0 ? a : b;
    }
}

class Program
{
    static void Main()
    {
        Pair<string, int> studentAge = new Pair<string, int>("Alice", 21);

        studentAge.Display();

        Console.WriteLine("Max: " + Utility.FindMax(15, 42));

        Console.WriteLine("Max: " + Utility.FindMax("apple", "banana"));
    }
}