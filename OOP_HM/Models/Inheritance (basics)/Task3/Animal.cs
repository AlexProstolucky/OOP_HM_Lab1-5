namespace OOP_Project.Models.Task3_Animals;

public abstract class Animal
{
    public float Weight { get; set; }
    public string Color { get; set; }

    protected Animal(string color, float weight)
    {
        Color = color;
        Weight = weight;
    }

    public abstract string MakeSound();
}