using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab15_Lambda_LINQ
{
    class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Product> products = new List<Product>()
            {
                new Product { Id = 1, Name = "Laptop", Price = 55000 },
                new Product { Id = 2, Name = "Mouse", Price = 1200 },
                new Product { Id = 3, Name = "Keyboard", Price = 2500 },
                new Product { Id = 4, Name = "Monitor", Price = 18000 },
                new Product { Id = 5, Name = "USB Drive", Price = 1500 }
            };

            // Filter products with price > 2000
            var expensiveProducts = products
                .Where(p => p.Price > 2000);
            Console.WriteLine("Subham Budhathoki");
            Console.WriteLine("Products with Price Greater Than 2000:");
            foreach (var product in expensiveProducts)
            {
                Console.WriteLine($"{product.Id} - {product.Name} - Rs. {product.Price}");
            }

            // Sort products by price in ascending order
            var sortedProducts = products
                .OrderBy(p => p.Price);

            Console.WriteLine("\nProducts Sorted by Price (Ascending):");
            foreach (var product in sortedProducts)
            {
                Console.WriteLine($"{product.Id} - {product.Name} - Rs. {product.Price}");
            }

            // Calculate average price
            double averagePrice = products.Average(p => p.Price);

            Console.WriteLine($"\nAverage Price: Rs. {averagePrice}");

            Console.ReadKey();
        }
    }
}