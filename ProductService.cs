
using System;
using System.Collections.Generic;

public class ProductService
{
    // Create a list to store products
    List<Product> products = new List<Product>();

    // Method to add products
    public void AddProduct(Product product)
    {
        products.Add(product);
        Console.WriteLine("Product Added Successfully!");
    }

    // Method to display products
    public void ListProducts()
    {
        Console.WriteLine("\nProduct List:");

        foreach (Product p in products)
        {
            Console.WriteLine("ID: " + p.Id);
            Console.WriteLine("Name: " + p.Name);
            Console.WriteLine("Price: " + p.Price);
            Console.WriteLine("Stock: " + p.Stock);
            Console.WriteLine("----------------");
        }
    }

    // Method to find products
    public void FindProduct(int id)
    {
        Product found = products.Find(p => p.Id == id);

        if (found != null)
        {
            Console.WriteLine("\nProduct Found!");
            Console.WriteLine("Name: " + found.Name);
            Console.WriteLine("Price: " + found.Price);
            Console.WriteLine("Stock: " + found.Stock);
        }
        else
        {
            Console.WriteLine("Product Not Found!");
        }
    }
}
