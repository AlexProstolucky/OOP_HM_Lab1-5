using System;

namespace OOP_Project.Models.Lab5;

public static class CatDemo
{
    public static void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Clear();
        Console.WriteLine("".PadRight(60, '='));
        Console.WriteLine("           ЗАВДАННЯ 4: КЛАС CAT (Lab5)");
        Console.WriteLine("".PadRight(60, '='));
        Console.WriteLine();

        var cat = new Cat("Барсик", Gender.Male);

        Console.WriteLine($"Створено кота: {cat}");
        Console.WriteLine();

        Console.WriteLine("Кіт стрибає 25 разів:");
        try
        {
            for (int i = 1; i <= 25; i++)
            {
                cat.Jump();
                Console.WriteLine($"Стрибок {i}: {cat.Energy:F1} енергії");
            }
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"\nПомилка: {ex.Message}");
            Console.WriteLine($"Енергія впала нижче {Cat.MinEnergy}. Кіт виснажений!");
        }

        Console.WriteLine($"\nПоточний стан: {cat}");

        Console.WriteLine("\nКіт спить...");
        cat.Sleep();
        Console.WriteLine($"Після сну: {cat}");

        Console.WriteLine("\nКіт знову стрибає 15 разів:");
        for (int i = 1; i <= 15; i++)
        {
            cat.Jump();
            if (i % 5 == 0) Console.WriteLine($"   Після {i} стрибків: {cat.Energy:F1}");
        }

        Console.WriteLine($"\nФінальний стан: {cat}");
        Console.WriteLine("\nЗавдання виконано успішно!");
        Console.WriteLine("".PadRight(60, '='));
    }
}