using System;

public partial class Car
{
    public string Model = "";
    public int Year;
}

public partial class Car
{
    public string EngineType = "";
    public int HorsePower;

    public void DisplayFullSpec()
    {
        Console.WriteLine($"{Year} {Model} - {EngineType} Engine, {HorsePower} HP");
    }
}

class Program
{
    static void Main()
    {
        Car car = new Car
        {
            Model = "Civic",
            Year = 2023,
            EngineType = "Hybrid",
            HorsePower = 180
        };

        car.DisplayFullSpec();
    }
}