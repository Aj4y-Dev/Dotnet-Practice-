using System;

class TemperatureLog
{
    private double[] temps = new double[7];

    public double this[int day]
    {
        get
        {
            if (day < 0 || day > 6)
                throw new IndexOutOfRangeException("Day must be between 0 and 6");

            return temps[day];
        }

        set
        {
            if (day < 0 || day > 6)
                throw new IndexOutOfRangeException("Day must be between 0 and 6");

            temps[day] = value;
        }
    }
}

class Program
{
    static void Main()
    {
        TemperatureLog log = new TemperatureLog();

        log[0] = 25.5;
        log[1] = 27.0;

        Console.WriteLine("Day 0 temp: " + log[0]);
        Console.WriteLine("Day 1 temp: " + log[1]);
    }
}