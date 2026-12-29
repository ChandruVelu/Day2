
//LINQ
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

class FoodOrder
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; }
    public string RestaurantName { get; set; }
    public double Amount { get; set; }
    public string Status { get; set; }
}

class InvalidOrderAmountException : Exception
{
    public InvalidOrderAmountException(string message) : base(message)
    {

    }
}

class Program
{

    static void Main()
    {
        List<FoodOrder> orders = new List<FoodOrder>
        {
            new FoodOrder { OrderId = 101, CustomerName = "Arun", RestaurantName = "Pizza Hut", Amount = 450, Status = "Pending" },
            new FoodOrder { OrderId = 102, CustomerName = "Priya", RestaurantName = "Dominos", Amount = 650, Status = "Delivered" },
            new FoodOrder { OrderId = 103, CustomerName = "John", RestaurantName = "KFC", Amount = 350, Status = "Preparing" },
            new FoodOrder { OrderId = 104, CustomerName = "Jane", RestaurantName = "Pizza Hut", Amount = 800, Status = "Delivered" },
            new FoodOrder { OrderId = 105, CustomerName = "Karthik", RestaurantName = "Dominos", Amount = 550, Status = "Pending" }
        };
        //OrderBy
        var sortedOrders = orders.OrderBy(o => o.Amount);

        foreach (var order in sortedOrders)
        {
            Console.WriteLine(order.CustomerName + " - " + order.Amount);
        }
        //Any
        var Pending = orders.Any(o => o.Status == "Pending");
        Console.WriteLine("Is there any pending order? " + Pending);

        //Where
        var pendingOrders = orders.Where(o => o.Status == "Pending");
        foreach (var order in pendingOrders)
        {
            Console.WriteLine($"OrderId: {order.OrderId}, CustomerName: {order.CustomerName}, RestaurantName: {order.RestaurantName}, Amount: {order.Amount}, Status: {order.Status}");
        }
        //Count
        int DelivaryCount = orders.Count(o => o.Status == "Delivered");
        Console.WriteLine("Count of delivered orders: " + DelivaryCount);

        //FirstOrDefault
        var ordr = orders.FirstOrDefault(o => o.OrderId == 103);
        if (ordr != null)
        {
            Console.WriteLine(ordr.CustomerName);
        }
        else
        {
            Console.WriteLine("Order not found");
        }

        //Sum
        var TotalOrders = orders.Sum(o => o.Amount);
        Console.WriteLine("Total amount of all orders: " + TotalOrders);

        //Select
        var name = orders.Select(o => o.CustomerName);
        foreach (var cus in name)
        {
            Console.WriteLine(cus);
        }

        //distinct
        var restaurantNames = orders.Select(o => o.RestaurantName).Distinct();
        foreach (var names in restaurantNames)
        {
            Console.WriteLine(names);
        }

        //Exception handling
        try
        {
            Console.WriteLine("Ener order amount:");
            double amount = Convert.ToDouble(Console.ReadLine());
        }
        catch
        {
            Console.WriteLine("Invalid input. Please enter a valid number.");
        }


        try
        {
            string customerName = "Arun";

            Console.WriteLine(customerName.Length);
        }
        catch (NullReferenceException)
        {
            Console.WriteLine("Customer details are not available.");
        }

        try
        {
            int totalAmount = 500;
            int persons = 0;

            int share = totalAmount / persons;

            Console.WriteLine("Share: " + share);
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Cannot divide by zero.");
        }

        try
        {
            int[] orderIds = { 101, 102, 103 };

            Console.WriteLine(orderIds[2]);
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("Invalid order index.");
        }

        try
        {
            string restaurantName = "";

            if (string.IsNullOrWhiteSpace(restaurantName))
            {
                throw new ArgumentException(
                    "Restaurant name cannot be empty.");
            }

            Console.WriteLine(restaurantName);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            Console.WriteLine("Execution completed.");
        }

        //custom Exception
        try
        {
            Console.WriteLine("Enter orderAmount:");
            double orderAmount = Convert.ToDouble(Console.ReadLine());
            if (orderAmount < 0)
            {
                throw new InvalidOrderAmountException("Order amount cannot be negative.");
            }
            Console.WriteLine("Orderplaced Successfully!");
            Console.WriteLine("OrderAmount:" + orderAmount);
        }
        catch (InvalidOrderAmountException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid input. Please enter a valid number.");
        }

        //Optional parameter
        {
            static void PlaceOrder(string customerName, string restaurantName = "Pizza Hut")
            {
                Console.WriteLine("Customer: " + customerName);
                Console.WriteLine("Restaurant: " + restaurantName);
            }
            static void Main(string[] args)
            {
                PlaceOrder("Arun");

                Console.WriteLine();

                PlaceOrder("Priya", "Dominos");
            }
        }       
}
}
