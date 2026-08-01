using System;

interface IMovable
{
    void Move();
}

interface IFlyable
{
    void Fly();
}

class Bird : IMovable, IFlyable
{
    public void Move()
    {
        Console.WriteLine("Bird is walking");
    }

    public void Fly()
    {
        Console.WriteLine("Bird is flying");
    }
}

class Car : IMovable
{
    public void Move()
    {
        Console.WriteLine("Car is driving");
    }
}

class Program
{
    static void Main()
    {
        IMovable[] movables =
        {
            new Bird(),
            new Car()
        };

        foreach (IMovable m in movables)
        {
            m.Move();
        }

        IFlyable flyer = new Bird();

        flyer.Fly();
    }
}