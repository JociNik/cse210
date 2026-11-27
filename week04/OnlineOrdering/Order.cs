using System.Diagnostics.CodeAnalysis;
using System.IO.Pipelines;

public class Order
{
    private Customer _customer;
    private List<Product> _products = new List<Product>();

    public float GetTotalCost()
    {
        float result = 0;

        foreach (Product product in _products)
        {
            result += product.GetTotalPrice();
        }

        if (_customer.LivesInTheUSA())
        {
            result += 5;
        }
        else
        {
            result += 35;
        }

        return result;
    }

    public string GetPackingLabel()
    {
        string result = "";

        foreach (Product product in _products)
        {
            result += $"ID: {product.GetID()} - {product.GetName()}";
            result += "\n";
        }

        return result;
    }

    public string GetShippingLabel()
    {
        string result = "";
        result += $"Name: {_customer.GetName()}\n";
        result += $"Address: {_customer.GetFullAddress()}";

        return result;
    }

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    public Order(Customer customer)
    {
        _customer = customer;
    }
}