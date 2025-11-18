namespace OOP_Project.Models.Task3_Animals;

public abstract class AnimalWithTail : Animal
{
    public float TailLength { get; set; }

    protected AnimalWithTail(string color, float weight, float tailLength)
        : base(color, weight)
    {
        TailLength = tailLength;
    }
}