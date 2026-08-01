using System;

struct Complex
{
    public double Real, Imaginary;

    public Complex(double r, double i)
    {
        Real = r;
        Imaginary = i;
    }
    public static Complex Add(Complex a, Complex b)
    {
        return new Complex(a.Real + b.Real, a.Imaginary + b.Imaginary);
    }
    public void Display()
    {
        Console.WriteLine($"{Real} + {Imaginary}i");
    }
}

enum Operation
{    Add,
    Subtract,
    Multiply,
    Divide
}

class Program
{
    static double Calculate(double a, double b, Operation op)
    {
        switch (op)
        {
            case Operation.Add:
                return a + b;

            case Operation.Subtract:
                return a - b;

            case Operation.Multiply:
                return a * b;

            case Operation.Divide:
                return b != 0 ? a / b : double.NaN;
            default:
                return 0;
        }
    }

    static void Main()
    {
        Complex c1 = new Complex(2, 3);
        Complex c2 = new Complex(1, 4);

        Complex sum = Complex.Add(c1, c2);

        sum.Display();
        Console.WriteLine("10 / 2 = " + Calculate(10, 2, Operation.Divide));
    }
}