using System;

class StudentMarks
{
    static void Main()
    {
        string[] names = { "Alice", "Bob", "Carol", "David", "Eva" };
        int[] marks = { 78, 92, 85, 92, 67 };

        int topperIndex = 0;

        for (int i = 1; i < marks.Length; i++)
        {
            if (marks[i] > marks[topperIndex])
                topperIndex = i;
        }

        for (int i = 0; i < names.Length; i++)
        {
            char[] chars = names[i].ToCharArray();

            Array.Reverse(chars);

            string reversed = new string(chars);

            Console.WriteLine($"{names[i]} - {marks[i]} marks (Reversed: {reversed})");
        }

        Console.WriteLine($"\nTopper: {names[topperIndex]} with {marks[topperIndex]} marks");
    }
}