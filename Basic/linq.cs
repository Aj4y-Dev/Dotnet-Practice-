using System;
using System.Linq;
using System.Collections.Generic;

class Student
{
    public string Name;
    public int Marks;

    public Student(string name, int marks)
    {
        Name = name;
        Marks = marks;
    }
}

class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>
        {
            new Student("Alice",82),
            new Student("Bob",68),
            new Student("Carol",91),
            new Student("David",74),
            new Student("Eva",88)
        };

        // Students scoring above 75
        var topStudents = students
            .Where(s => s.Marks > 75)
            .OrderByDescending(s => s.Marks);

        Console.WriteLine("Students scoring above 75:");

        foreach (var s in topStudents)
        {
            Console.WriteLine($"{s.Name}: {s.Marks}");
        }

        // Average
        double average = students.Average(s => s.Marks);

        Console.WriteLine($"\nClass Average: {average:F2}");

        // Topper
        Student topper = students
            .OrderByDescending(s => s.Marks)
            .First();

        Console.WriteLine($"Topper: {topper.Name} with {topper.Marks} marks");
    }
}