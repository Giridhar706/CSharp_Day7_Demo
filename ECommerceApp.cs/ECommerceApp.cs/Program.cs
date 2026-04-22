using System;
using System.IO;

class Program
{
    static void Main()
    {
        ProductCollection inventory = new ProductCollection();

        Console.Write("Enter number of products: ");
        int n = int.Parse(Console.ReadLine());

        
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("\nEnter product details:");

            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Price: ");
            double price = double.Parse(Console.ReadLine());

            Console.Write("Quantity: ");
            int qty = int.Parse(Console.ReadLine());

            inventory.Add(new Product(name, price, qty));
        }

        using (StreamWriter sw = new StreamWriter("products.txt"))
        {
            foreach (var p in inventory.GetAll())
            {
                sw.WriteLine(p.GetData());
            }
        }

        Console.WriteLine("\nData saved to file!");


        Console.WriteLine("\nReading from file:");
        string[] lines = File.ReadAllLines("products.txt");
        foreach (var line in lines)
        {
            Console.WriteLine(line);
        }

        Console.WriteLine("\nFirst product name: " + inventory[0].Name);


        inventory[0] = new Product("UpdatedItem", 500, 2);
        Console.WriteLine("Updated first product: " + inventory[0].Name);

        Console.ReadLine();
    }
}