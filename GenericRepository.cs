using System;
using System.Collections.Generic;

class Customer
{
    public int CustomerId { get; set; }
    public string CustomerName { get; set; }

    public override string ToString()
    {
        return "Customer ID: " + CustomerId +
               ", Customer Name: " + CustomerName;
    }
}

class Product
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }

    public override string ToString()
    {
        return "Product ID: " + ProductId +
               ", Product Name: " + ProductName;
    }
}

class Repository<T>
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public void Display()
    {
        foreach (T item in items)
        {
            Console.WriteLine(item);
        }
    }
}

class Generic
{
    static void Main(String[] args)
    {
        // Customer Repository
        Repository<Customer> customerRepository =
            new Repository<Customer>();

        customerRepository.Add(new Customer
        {
            CustomerId = 101,
            CustomerName = "Aman"
        });

        customerRepository.Add(new Customer
        {
            CustomerId = 102,
            CustomerName = "Rahul"
        });

        Console.WriteLine("--- Customer Details ---");
        customerRepository.Display();


        // Product Repository
        Repository<Product> productRepository =
            new Repository<Product>();

        productRepository.Add(new Product
        {
            ProductId = 1,
            ProductName = "Laptop"
        });

        productRepository.Add(new Product
        {
            ProductId = 2,
            ProductName = "Mobile"
        });

        Console.WriteLine("\n--- Product Details ---");
        productRepository.Display();

        Console.ReadLine();
    }
}