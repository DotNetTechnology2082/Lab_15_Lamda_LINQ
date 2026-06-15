using System;
using System.Collections.Generic;
using System.Linq;

namespace ProductLinqDemo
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
            List<Product> products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop",      Price = 55000 },
                new Product { Id = 2, Name = "Mouse",       Price = 500   },
                new Product { Id = 3, Name = "Keyboard",    Price = 1500  },
                
            };

            // Step 4: Apply LINQ with Lambda Expression to filter products where price > 2000
            Console.WriteLine("Products with Price > 2000:");
        
            var expensiveProducts = products.Where(p => p.Price > 2000);

            foreach (var p in expensiveProducts)
            {
                Console.WriteLine($"Id: {p.Id}, Name: {p.Name}, Price: {p.Price}");
            }

            // Step 5: Sort products using OrderBy in ascending order
            Console.WriteLine("\nProducts sorted by Price (Ascending):");
          
            var sortedProducts = products.OrderBy(p => p.Price);

            foreach (var p in sortedProducts)
            {
                Console.WriteLine($"Id: {p.Id}, Name: {p.Name}, Price: {p.Price}");
            }

            // Step 6: Calculate average price using Average method
            double averagePrice = products.Average(p => p.Price);

            // Step 7: Display the results
            Console.WriteLine("\nAverage Price of All Products:");
            
            Console.WriteLine($"Average Price: {averagePrice:F2}");
        }
    }
}