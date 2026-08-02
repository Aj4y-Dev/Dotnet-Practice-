using System;

class InvalidOperatorException : Exception
{
    public InvalidOperatorException(string message) : base(message)
    {
    }
}

class Program
{
    static double Calculate(double a, double b, string op)
    {
        switch (op)
        {
            case "+":
                return a + b;

            case "-":
                return a - b;

            case "*":
                return a * b;

            case "/":
                if (b == 0)
                    throw new DivideByZeroException("Cannot divide by zero.");

                return a / b;

            default:
                throw new InvalidOperatorException($"Operator '{op}' is not supported.");
        }
    }

    static void Main()
    {
        try
        {
            Console.Write("Enter first number: ");

            double a = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter operator (+,-,*,/): ");

            string op = Console.ReadLine() ?? "";

            Console.Write("Enter second number: ");

            double b = Convert.ToDouble(Console.ReadLine());

            double result = Calculate(a, b, op);

            Console.WriteLine("Result: " + result);
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Please enter valid numbers.");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        catch (InvalidOperatorException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            Console.WriteLine("Calculation attempt finished.");
        }
    }
}