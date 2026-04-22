using System;

public class Product
{
    private double price;
    private int quantity;

    public string Name { get; set; }

    public double Price
    {
        get { return price; }
        set
        {
            if (value < 0)
                Console.WriteLine("Price cannot be negative!");
            else
                price = value;
        }
    }

    public int Quantity
    {
        get { return quantity; }
        set
        {
            if (value < 0)
                Console.WriteLine("Quantity cannot be negative!");
            else
                quantity = value;
        }
    }

    public Product(string name, double price, int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }

    public string GetData()
    {
        return Name + "," + Price + "," + Quantity;
    }
}