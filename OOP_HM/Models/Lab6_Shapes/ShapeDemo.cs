using System;
using System.Linq;

namespace OOP_Project.Models.Lab6_Shapes;

public static class ShapesDemo
{
    public static void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Clear();
        Console.WriteLine("".PadRight(70, '='));
        Console.WriteLine("           ЗАВДАННЯ 5: АБСТРАКТНИЙ КЛАС SHAPE");
        Console.WriteLine("".PadRight(70, '='));
        Console.WriteLine();

        Shape[] shapes =
        {
            new Circle("Коло Сонце", 10),
            new Circle("Коло Місяць", 5),
            new Square("Квадрат Поле", 8),
            new Square("Квадрат Віконце", 3)
        };

        Console.WriteLine("a) Усі фігури:");
        Console.WriteLine("".PadRight(50, '-'));
        foreach (var shape in shapes)
            Console.WriteLine(shape);
        Console.WriteLine();

        var circles = shapes.OfType<Circle>();
        var squares = shapes.OfType<Square>();

        var biggestCircle = circles.MaxBy(c => c.Area());
        var biggestSquare = squares.MaxBy(s => s.Area());

        Console.WriteLine("b) Найбільші за площею:");
        Console.WriteLine("".PadRight(50, '-'));
        Console.WriteLine($"Найбільше коло: {biggestCircle}");
        Console.WriteLine($"Найбільший квадрат: {biggestSquare}");

        Console.WriteLine();
        Console.WriteLine("Завдання виконано успішно!");
        Console.WriteLine("".PadRight(70, '='));
    }
}