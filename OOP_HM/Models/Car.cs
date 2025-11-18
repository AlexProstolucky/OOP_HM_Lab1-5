using System;
using System.Collections.Generic;
using System.Linq;

namespace OOP_Project.Models;

public class Car
{
    public const string CompanyName = "MyAuto Inc.";

    private string _name;
    private string _color;
    private double _price;

    public string Name
    {
        get => _name;
        set => _name = string.IsNullOrWhiteSpace(value) ? "Невідомо" : value.Trim();
    }

    public string Color
    {
        get => _color;
        set => _color = string.IsNullOrWhiteSpace(value) ? "white" : value.Trim();
    }

    public double Price
    {
        get => _price;
        set => _price = value >= 0 ? value : 0;
    }

    public Car() : this("Невідомо", "white", 0) { }

    public Car(string name, string color, double price)
    {
        Name = name;
        Color = color;
        Price = price;
    }

    public void Input()
    {
        Console.Write("Назва моделі: ");
        Name = Console.ReadLine()!;

        Console.Write("Колір: ");
        Color = Console.ReadLine()!;

        Console.Write("Ціна (грн): ");
        if (double.TryParse(Console.ReadLine(), out double p))
            Price = p;
        else
            Price = 0;
    }

    public void Print() => Console.WriteLine(ToString());

    public override string ToString()
    {
        return $"{CompanyName} | {Name} | {Color} | {Price:N2} грн";
    }

    public void ChangePrice(double percentage)
    {
        Price *= (1 + percentage / 100.0);
    }

    public static void RunFullDemo()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Clear();
        Console.WriteLine("=== ДЕМОНСТРАЦІЯ КЛАСУ CAR ===\n");

        var cars = new List<Car>();

        Console.WriteLine("Введіть дані про 3 автомобілі:\n");
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"--- Автомобіль {i} ---");
            var car = new Car();
            car.Input();
            cars.Add(car);
            Console.WriteLine();
        }

        Console.WriteLine("=== Початкові дані ===");
        foreach (var car in cars)
            car.Print();

        Console.WriteLine("\nЗастосовуємо знижку 10%...");
        foreach (var car in cars)
            car.ChangePrice(-10);

        Console.WriteLine("=== Після знижки 10% ===");
        foreach (var car in cars)
            car.Print();

        Console.Write("\nВведіть новий колір для білих автомобілів: ");
        string newColor = Console.ReadLine()!.Trim();

        if (!string.IsNullOrEmpty(newColor))
        {
            int count = cars.Count(c =>
                string.Equals(c.Color, "white", StringComparison.OrdinalIgnoreCase));

            if (count > 0)
            {
                foreach (var car in cars)
                {
                    if (string.Equals(car.Color, "white", StringComparison.OrdinalIgnoreCase))
                        car.Color = newColor;
                }
                Console.WriteLine($"Перефарбовано {count} авто у колір \"{newColor}\"");
            }
            else
            {
                Console.WriteLine("Білих авто не знайдено.");
            }
        }

        Console.WriteLine("\n=== Фінальний стан ===");
        foreach (var car in cars)
            Console.WriteLine(car);  

        Console.WriteLine("\nДемонстрація завершена!");
    }
}