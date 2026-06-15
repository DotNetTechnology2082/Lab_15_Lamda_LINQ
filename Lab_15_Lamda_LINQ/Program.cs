using System;
using System.Collections.Generic;
using System.Linq;

class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
}

class Program
{
    static void Main()
    {
        List<Product> products = new List<Product>()
        {
            new Product { Id = 1, Name = "Laptop", Price = 50000 },
            new Product { Id = 2, Name = "Mouse", Price = 1500 },
            new Product { Id = 3, Name = "Keyboard", Price = 2500 },
            new Product { Id = 4, Name = "Monitor", Price = 18000 },
            new Product { Id = 5, Name = "USB Drive", Price = 1200 }
        };

        // Products with price > 2000
        var expensiveProducts = products.Where(p => p.Price > 2000);

        Console.WriteLine("Products with Price > 2000:");
        foreach (var p in expensiveProducts)
        {
            Console.WriteLine($"{p.Id}\t{p.Name}\t{p.Price}");
        }

        // Sort by price in ascending order
        var sortedProducts = products.OrderBy(p => p.Price);

        Console.WriteLine("\nProducts Sorted by Price (Ascending):");
        foreach (var p in sortedProducts)
        {
            Console.WriteLine($"{p.Id}\t{p.Name}\t{p.Price}");
        }

        // Average price
        double avgPrice = products.Average(p => p.Price);

        Console.WriteLine($"\nAverage Price: {avgPrice}");
    }
}