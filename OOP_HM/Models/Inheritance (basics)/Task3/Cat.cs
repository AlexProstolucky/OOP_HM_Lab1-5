namespace OOP_Project.Models.Task3_Animals;

public class Cat : AnimalWithTail
{
    public Cat(string color, float weight, float tailLength)
        : base(color, weight, tailLength) { }

    private string Purr() => "purrrrrrrr";
    private string Meow() => "Meow";

    public override string MakeSound() => Purr() + " " + Meow();

    public override string ToString()
        => $"This is a Cat, Color = {Color}, Weight = {Weight}, TailLength = {TailLength}";
}