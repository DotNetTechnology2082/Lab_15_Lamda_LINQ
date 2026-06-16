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
            new Product { Id = 1, Name = "Laptop", Price = 70000 },
            new Product { Id = 2, Name = "Mouse", Price = 1000 },
            new Product { Id = 3, Name = "Keyboard", Price = 2500 },
            new Product { Id = 4, Name = "Monitor", Price = 25000 },
            new Product { Id = 5, Name = "Pen Drive", Price = 1200 }
        };

        // Products with price > 2000
        var expensiveProducts = products.Where(p => p.Price > 2000);

        Console.WriteLine("Products with Price Greater Than 2000:");
        foreach (var product in expensiveProducts)
        {
            Console.WriteLine($"{product.Name} - Rs. {product.Price}");
        }

        // Sort products by price
        var sortedProducts = products.OrderBy(p => p.Price);

        Console.WriteLine("\nProducts Sorted by Price (Ascending):");
        foreach (var product in sortedProducts)
        {
            Console.WriteLine($"{product.Name} - Rs. {product.Price}");
        }

        // Average price
        double averagePrice = products.Average(p => p.Price);

        Console.WriteLine($"\nAverage Price: Rs. {averagePrice}");

        Console.ReadKey();
    }
}
