using System;
using System.Collections.Generic;
using System.Linq;

class Product
{
    public int Id;
    public string Name;
    public double Price;

    public Product(int id, string name, double price)
    {
        Id = id;
        Name = name;
        Price = price;
    }
}

class Program
{
    static void Main()
    {
        // Create list of products
        List<Product> products = new List<Product>()
        {
            new Product(1, "Laptop", 50000),
            new Product(2, "Mouse", 1500),
            new Product(3, "Keyboard", 2500),
            new Product(4, "Mobile", 20000),
            new Product(5, "USB Cable", 500)
        };

        // 1. Products with price > 2000
        var expensiveProducts = products.Where(p => p.Price > 2000);

        Console.WriteLine("Products with price > 2000:");
        foreach (var p in expensiveProducts)
        {
            Console.WriteLine(p.Name + " - " + p.Price);
        }

        Console.WriteLine("\nSorted products by price (ascending):");

        // 2. Sort by price ascending
        var sortedProducts = products.OrderBy(p => p.Price);

        foreach (var p in sortedProducts)
        {
            Console.WriteLine(p.Name + " - " + p.Price);
        }

        // 3. Average price
        double averagePrice = products.Average(p => p.Price);

        Console.WriteLine("\nAverage Price: " + averagePrice);
    }
}