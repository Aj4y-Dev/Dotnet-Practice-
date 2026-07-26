using System;

class Vehicle
{
    public string Brand;

    public Vehicle(string brand)
    {
        Brand = brand;
    }

    public void Start()
    {
        Console.WriteLine($"{Brand} vehicle is starting...");
    }
}

class Car : Vehicle
{
    public int NumberOfDoors;

    public Car(string brand, int doors) : base(brand)
    {
        NumberOfDoors = doors;
    }

    public void StartCar()
    {
        base.Start();

        Console.WriteLine($"Car with {NumberOfDoors} doors is ready to drive.");
    }
}

class Program
{
    static void Main()
    {
        Car myCar = new Car("Toyota", 4);

        myCar.StartCar();
    }
}