using System;

class Employee
{
    public virtual double CalculateBonus()
    {
        return 1000;
    }

    public void PrintPolicy()
    {
        Console.WriteLine("Standard employee bonus policy");
    }
}

class Manager : Employee
{
    public override double CalculateBonus()
    {
        return 5000;
    }

    public new void PrintPolicy()
    {
        Console.WriteLine("Manager-specific bonus policy");
    }
}

class Program
{
    static void Main()
    {
        Employee e = new Manager();

        Console.WriteLine("Bonus: " + e.CalculateBonus());

        e.PrintPolicy();

        Manager m = new Manager();

        m.PrintPolicy();
    }
}