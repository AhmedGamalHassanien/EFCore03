using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NorthwindEFCoreDemo
{
    #region Models
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int? CategoryId { get; set; }
        public decimal? UnitPrice { get; set; }
        public short? UnitsInStock { get; set; }

        public Category Category { get; set; }
    }

    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }

        public List<Product> Products { get; set; }
    }

    public class Customer
    {
        public string CustomerId { get; set; }
        public string CompanyName { get; set; }
        public string ContactName { get; set; }

        public List<Order> Orders { get; set; }
    }

    public class Order
    {
        public int OrderId { get; set; }
        public string CustomerId { get; set; }
        public DateTime? OrderDate { get; set; }

        public Customer Customer { get; set; }
    }
    #endregion

    #region DbContext
    public class NorthwindContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
           
            optionsBuilder.UseSqlServer(@"Server=.;Database=Northwind;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
    #endregion

    class Program
    {
        static void Main(string[] args)
        {
            using var context = new NorthwindContext();

            #region Select Example
            Console.WriteLine("=== All Products ===");
            var products = context.Products.ToList();
            foreach (var p in products)
            {
                Console.WriteLine($"{p.ProductId} - {p.ProductName} - {p.UnitPrice}");
            }
            #endregion

            #region Insert Example
            Console.WriteLine("\n=== Insert New Category ===");
            var newCategory = new Category { CategoryName = "Beginner Demo Category" };
            context.Categories.Add(newCategory);
            context.SaveChanges();
            Console.WriteLine("Inserted Category!");
            #endregion

            #region Update Example
            Console.WriteLine("\n=== Update Product ===");
            var firstProduct = context.Products.FirstOrDefault();
            if (firstProduct != null)
            {
                firstProduct.UnitPrice = (firstProduct.UnitPrice ?? 0) + 1;
                context.SaveChanges();
                Console.WriteLine($"Updated {firstProduct.ProductName}, new price = {firstProduct.UnitPrice}");
            }
            #endregion

            #region Delete Example
            Console.WriteLine("\n=== Delete Category ===");
            var categoryToDelete = context.Categories.FirstOrDefault(c => c.CategoryName == "Beginner Demo Category");
            if (categoryToDelete != null)
            {
                context.Categories.Remove(categoryToDelete);
                context.SaveChanges();
                Console.WriteLine("Deleted Category!");
            }
            #endregion

            #region Join Example
            Console.WriteLine("\n=== Products with Categories ===");
            var productWithCategories = context.Products.Include(p => p.Category).Take(5).ToList();
            foreach (var p in productWithCategories)
            {
                Console.WriteLine($"{p.ProductName} belongs to {p.Category?.CategoryName}");
            }
            #endregion
        }
    }
}
