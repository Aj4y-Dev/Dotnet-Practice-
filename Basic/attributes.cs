using System;
using System.Reflection;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
class ReviewedAttribute : Attribute
{
    public string ReviewerName;
    public string Date { get; set; } = "";

    public ReviewedAttribute(string reviewerName)
    {
        ReviewerName = reviewerName;
    }
}

class Calculator
{
    [Reviewed("John", Date = "2026-01-15")]
    public int Add(int a, int b)
    {
        return a + b;
    }

    [Reviewed("Sara", Date = "2026-02-10")]
    public int Multiply(int a, int b)
    {
        return a * b;
    }

    public int Subtract(int a, int b)
    {
        return a - b;
    }
}

class Program
{
    static void Main()
    {
        Type type = typeof(Calculator);

        foreach (MethodInfo method in type.GetMethods())
        {
            ReviewedAttribute? attr =
                (ReviewedAttribute?)Attribute.GetCustomAttribute(
                    method,
                    typeof(ReviewedAttribute));

            if (attr != null)
            {
                Console.WriteLine($"{method.Name} reviewed by {attr.ReviewerName} on {attr.Date}");
            }
        }
    }
}