namespace OOP_Project.Models.Lab6_Shapes;

public abstract class Shape
{
    protected Shape(string name) => Name = name;

    public string Name { get; }

    public abstract double Area();
    public abstract double Perimeter();

    public override string ToString()
        => $"{Name}: Площа = {Area():F2}, Периметр = {Perimeter():F2}";
}