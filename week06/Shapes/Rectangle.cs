public class Rectangle : Shape
{
    private double _length;
    private double _width;


    public override double GetArea()
    {
        return (double)(_length * _width);
    }


    public Rectangle(string color, double length, double width) : base(color)
    {
        _length = length;
        _width = width;
    }
}