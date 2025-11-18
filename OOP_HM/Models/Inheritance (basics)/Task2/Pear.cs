namespace OOP_Project.Models.Task2_Fruits;

public class Pear : Fruit
{
    public string Variety { get; set; }
    public string Color { get; set; }

    public Pear(string variety, string color) : base("Груша")
    {
        Variety = variety;
        Color = color;
    }

    public override string ToString()
        => $"Груша | Сорт: {Variety} | Колір: {Color}";
}