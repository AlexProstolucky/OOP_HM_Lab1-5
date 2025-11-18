namespace OOP_Project.Models.Task3_Animals;

public class Dog : AnimalWithTail
{
    public Dog(string color, float weight, float tailLength)
        : base(color, weight, tailLength) { }

    public override string MakeSound() => "Woof";

    public override string ToString()
        => $"This is a Dog, Color = {Color}, Weight = {Weight}, TailLength = {TailLength}";
}