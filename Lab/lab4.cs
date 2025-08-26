namespace ConsoleApp1.Lab;
using System;
class Product
{
    public string Name;
    public string Category;
    public double Price;
    public int StockQuantity;

    static Product()
    {
        Console.WriteLine("Static constructor called.");
    }
    public Product()
    {
        Name = "Unknown";
        Category = "General";
        Price = 0.0;
        StockQuantity = 0;
    }

    public Product(string name, string category, double price, int stockQuantity)
    {
        Name = name;
        Category = category;
        Price = price;
        StockQuantity = stockQuantity;
    }
    public void DisplayProduct()
    {
Console.WriteLine($"Name: {Name}, Category: {Category}, Price: {Price:F2}, StockQuantity: {StockQuantity}");
    }
}
// class Program
// {
//     static void Main(string[] args)
//     {
//         Product myProduct1 = new Product();
//         myProduct1.DisplayProduct();
//         Product myProduct2 = new Product("Laptop", "Electronics", 999.99, 10);
//         myProduct2.DisplayProduct();
//     }
// }
