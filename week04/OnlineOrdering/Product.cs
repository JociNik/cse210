public class Product
{
    private string _name;
    private int _id;
    private float _unitPrice;
    private int _quantity;

    public float GetUnitPrice()
    {
        return _unitPrice;
    }
    public float GetTotalPrice()
    {
        return _unitPrice * _quantity;
    }

    public string GetName()
    {
        return _name;
    }

    public int GetID()
    {
        return _id;
    }

    public Product(string name, int id, float unitPrice)
    {
        _name = name;
        _id = id;
        _unitPrice = unitPrice;
        _quantity = 1;
    }
    public Product(string name, int id, float unitPrice, int quantity)
    {
        _name = name;
        _id = id;
        _unitPrice = unitPrice;
        _quantity = quantity;
    }
}