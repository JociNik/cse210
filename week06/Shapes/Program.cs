using System;

class Program
{
    static void Main(string[] args)
    {
        List<Shape> myShapes = new List<Shape>();

        myShapes.Add(new Square("Green", 3));
        myShapes.Add(new Rectangle("Pink", 3, 4));
        myShapes.Add(new Circle("Red", 5));

        foreach (Shape shape in myShapes)
        {
            Console.WriteLine($"Color {shape.GetColor()}");
            Console.WriteLine($"Area {shape.GetArea()}");
        }
    }
}