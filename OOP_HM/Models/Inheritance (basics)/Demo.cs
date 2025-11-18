
using OOP_Project.Models.Task1_Inheritance;
using OOP_Project.Models.Task2_Fruits;
using OOP_Project.Models.Task3_Animals;

namespace OOP_Project.Models.InheritanceDemo;

public static class Demo
{
    public static void RunAllTasks()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Clear();
        Console.WriteLine("".PadRight(60, '='));
        Console.WriteLine("   ДЕМОНСТРАЦІЯ УСІХ ЗАВДАНЬ З СПАДКУВАННЯ ТА ПОЛІМОРФІЗМУ");
        Console.WriteLine("".PadRight(60, '='));
        Console.WriteLine();

        Console.WriteLine("ЗАВДАННЯ 1: ФІГУРИ");
        Console.WriteLine("".PadRight(50, '-'));

        var circle = new Circle(7);
        var rectangle = new Rectangle(5, 8);

        Console.WriteLine("Коло (радіус = 7):");
        circle.PrintInfo();
        Console.WriteLine();

        Console.WriteLine("Прямокутник (5 × 8):");
        rectangle.PrintInfo();
        Console.WriteLine();

        Console.WriteLine("ЗАВДАННЯ 2: ФРУКТИ");
        Console.WriteLine("".PadRight(50, '-'));

        var apple1 = new Apple("Антонівка", "Зелений");
        var apple2 = new Apple("Голден", "Жовтий");
        var pear = new Pear("Конференція", "Коричневий");

        Console.WriteLine(apple1);
        Console.WriteLine(apple2);
        Console.WriteLine(pear);
        Console.WriteLine();

        Console.WriteLine("ЗАВДАННЯ 3: ТВАРИНИ");
        Console.WriteLine("".PadRight(50, '-'));

        Animal[] animals =
        {
            new Cat("Сірий", 4.5f, 28.0f),
            new Dog("Рудий", 12.3f, 40.0f),
            new Cat("Чорний", 3.8f, 25.0f),
            new Dog("Білий", 25.0f, 50.0f)
        };

        foreach (var animal in animals)
        {
            Console.WriteLine(animal);                  
            Console.WriteLine($"Звук: {animal.MakeSound()}"); 
            Console.WriteLine();
        }

        Console.WriteLine("УСІ ЗАВДАННЯ ВИКОНАНО УСПІШНО!");
        Console.WriteLine("".PadRight(60, '='));
    }
}