namespace OOP_Project.Models.Task1_Inheritance;

public abstract class Figure
{
    public abstract double CalculateArea();
    public abstract double CalculatePerimeter();

    public virtual void PrintInfo()
    {
        Console.WriteLine($"Площа: {CalculateArea():F2}");
        Console.WriteLine($"Периметр: {CalculatePerimeter():F2}");
    }
}