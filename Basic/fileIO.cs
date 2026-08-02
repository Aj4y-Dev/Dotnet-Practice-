using System;
using System.IO;

class Program
{
    static void Main()
    {
        string path = "records.txt";

        // Write data into file
        using (StreamWriter sw = new StreamWriter(path))
        {
            Console.Write("How many students? ");

            int n = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Enter name and marks for student {i + 1} (comma separated): ");

                string entry = Console.ReadLine();

                sw.WriteLine(entry);
            }
        }

        // Read file and calculate average
        int total = 0;
        int count = 0;

        using (StreamReader sr = new StreamReader(path))
        {
            string line;

            while ((line = sr.ReadLine()) != null)
            {
                string[] parts = line.Split(',');

                Console.WriteLine($"Name: {parts[0].Trim()}, Marks: {parts[1].Trim()}");

                total += Convert.ToInt32(parts[1].Trim());

                count++;
            }
        }

        Console.WriteLine($"Average Marks: {(double)total / count:F2}");
    }
}