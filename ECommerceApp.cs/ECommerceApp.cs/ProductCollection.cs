using System.Collections.Generic;

public class ProductCollection
{
    private List<Product> products = new List<Product>();

    // Indexer
    public Product this[int index]
    {
        get { return products[index]; }
        set { products[index] = value; }
    }

    public void Add(Product p)
    {
        products.Add(p);
    }

    public List<Product> GetAll()
    {
        return products;
    }
}
