public class Customer
{
    private string _name;
    private Address _address;

    public string GetName()
    {
        return _name;
    }

    public string GetFullAddress()
    {
        return _address.GetFullAddress();
    }

    public bool LivesInTheUSA()
    {
        return _address.LivesInTheUSA();
    }

    public Customer(string name, Address address)
    {
        _name = name;
        _address = address;
    }
}