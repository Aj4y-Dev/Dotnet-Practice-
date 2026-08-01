using System;

abstract class Employee
{
    public string Name;

    public Employee(string name)
    {
        Name = name;
    }

    public abstract double CalculateSalary();

    public void DisplayDetails()
    {
        Console.WriteLine($"{Name}: Salary = Rs.{CalculateSalary()}");
    }
}

class PermanentEmployee : Employee
{
    public double BaseSalary;

    public PermanentEmployee(string name, double baseSalary)
        : base(name)
    {
        BaseSalary = baseSalary;
    }

    public override double CalculateSalary()
    {
        return BaseSalary + 5000;
    }
}

sealed class ContractEmployee : Employee
{
    public double HourlyRate;
    public int HoursWorked;

    public ContractEmployee(string name, double rate, int hours)
        : base(name)
    {
        HourlyRate = rate;
        HoursWorked = hours;
    }

    public override double CalculateSalary()
    {
        return HourlyRate * HoursWorked;
    }
}

class Program
{
    static void Main()
    {
        Employee e1 = new PermanentEmployee("Ram", 20000);

        Employee e2 = new ContractEmployee("Shyam", 500, 80);

        e1.DisplayDetails();

        e2.DisplayDetails();
    }
}