using System;
using System.Threading.Tasks;

class FoodDeliveryDemo
{
    static async Task PrepareFoodAsync()
    {
        Console.WriteLine("Preparing food...");

        await Task.Delay(3000);

        Console.WriteLine("Food is ready.");
    }

    static async Task ArrangeDeliveryAsync()
    {
        Console.WriteLine("Arranging delivery rider...");

        await Task.Delay(2000);

        Console.WriteLine("Rider is ready.");
    }

    static async Task DeliverOrderAsync()
    {
        Console.WriteLine("Both food and rider are ready. Delivering order...");

        await Task.Delay(1000);

        Console.WriteLine("Order delivered successfully!");
    }

    static async Task Main()
    {
        try
        {
            Console.WriteLine("Order placed.");

            Task foodTask = PrepareFoodAsync();

            Task riderTask = ArrangeDeliveryAsync();

            await Task.WhenAll(foodTask, riderTask);

            await DeliverOrderAsync();
        }
        catch(Exception ex)
        {
            Console.WriteLine("Error during delivery process: " + ex.Message);
        }
    }
}