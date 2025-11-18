namespace OOP_Project.Models.Task2_Fruits;

public class Apple : Fruit
{
    public string Variety { get; set; }
    public string Color { get; set; }

    public Apple(string variety, string color) : base("Яблуко")
    {
        Variety = variety;
        Color = color;
    }

    public override string ToString()
        => $"Яблуко | Сорт: {Variety} | Колір: {Color}";
}