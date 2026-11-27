using System;

class Program
{
    static void Main(string[] args)
    {
        Order order1 = new Order(new Customer("Magnus Oogerbooger", new Address("Fake Street, 555", "Holladay", "Utah", "USA")));
        order1.AddProduct(new Product("Milk", 1, 2.55f, 3));
        order1.AddProduct(new Product("Basketball", 2, 5f));

        Order order2 = new Order(new Customer("Bibi Babydoll", new Address("Rua Conde Bernadotte, 26 - Leblon", "Rio de Janeiro", "RJ", "Brasil")));
        order2.AddProduct(new Product("Orange", 1, .50f, 10));
        order2.AddProduct(new Product("Sonic The Hedgehog Plushie", 2, 35f));

        Console.WriteLine($"{order1.GetShippingLabel()}");
        Console.WriteLine($"{order1.GetPackingLabel()}");
        Console.WriteLine($"Total Cost: {order1.GetTotalCost()}");
        Console.WriteLine($"");

        Console.WriteLine($"{order2.GetShippingLabel()}");
        Console.WriteLine($"{order2.GetPackingLabel()}");
        Console.WriteLine($"Total Cost: {order2.GetTotalCost()}");
        Console.WriteLine($"");
    }
}