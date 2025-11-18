namespace OOP_Project.Models.Task2_Fruits;

public class Fruit
{
    public string Name { get; set; }

    public Fruit(string name) => Name = name;

    public override string ToString() => $"Фрукт: {Name}";
}