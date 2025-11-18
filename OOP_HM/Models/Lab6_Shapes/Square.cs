namespace OOP_Project.Models.Lab6_Shapes;

public class Square : Shape
{
    public double Side { get; }

    public Square(string name, double side) : base(name)
        => Side = side;

    public override double Area() => Side * Side;
    public override double Perimeter() => 4 * Side;
}