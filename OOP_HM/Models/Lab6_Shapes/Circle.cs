namespace OOP_Project.Models.Lab6_Shapes;

public class Circle : Shape
{
    public double Radius { get; }

    public Circle(string name, double radius) : base(name)
        => Radius = radius;

    public override double Area() => Math.PI * Radius * Radius;
    public override double Perimeter() => 2 * Math.PI * Radius;
}