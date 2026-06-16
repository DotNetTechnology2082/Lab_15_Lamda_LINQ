using System;
using System.Collections.Generic;
using System.Linq;

namespace ProductLINQDemo
{
    class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Price { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Product Management System - By Swastika Bista \n");

            // Creating a list of products
            List<Product> products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Price = 55000 },
                new Product { Id = 2, Name = "Keyboard", Price = 1500 },
                new Product { Id = 3, Name = "Mouse", Price = 800 },
                new Product { Id = 4, Name = "Monitor", Price = 12000 },
                new Product { Id = 5, Name = "Headphones", Price = 2500 }
            };

            // Display products with price greater than 2000
            var expensiveProducts = products.Where(p => p.Price > 2000);

            Console.WriteLine("Products with Price Greater Than 2000:");
            foreach (var product in expensiveProducts)
            {
                Console.WriteLine($"ID: {product.Id}, Name: {product.Name}, Price: {product.Price}");
            }

            // Display products sorted by price in ascending order
            var sortedProducts = products.OrderBy(p => p.Price);

            Console.WriteLine("\nProducts Sorted by Price (Ascending):");
            foreach (var product in sortedProducts)
            {
                Console.WriteLine($"ID: {product.Id}, Name: {product.Name}, Price: {product.Price}");
            }

            // Calculate and display average price
            double averagePrice = products.Average(p => p.Price);

            Console.WriteLine($"\nAverage Price of Products: {averagePrice:F2}");

            Console.ReadKey();
        }
    }
}
