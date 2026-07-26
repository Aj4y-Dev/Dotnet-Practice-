using System;

class Rectangle
{
    private double width, height;

    public double Width
    {
        get { return width; }
        set { width = value < 0 ? 0 : value; }
    }

    public double Height
    {
        get { return height; }
        set { height = value < 0 ? 0 : value; }
    }

    public double Area => width * height;
}

class Program
{
    static void Main()
    {
        Rectangle r = new Rectangle();

        r.Width = 10;
        r.Height = 5;

        Console.WriteLine("Area: " + r.Area);

        r.Height = -20;

        Console.WriteLine("Area after invalid height: " + r.Area);
    }
}