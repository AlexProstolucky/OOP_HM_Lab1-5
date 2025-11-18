using System;

namespace OOP_Project.Models;

public class Person
{
    private string _name;
    private DateTime _birthDate;

    public string Name => _name;
    public DateTime BirthDate => _birthDate;

    public Person()
    {
        _name = "Unknown";
        _birthDate = DateTime.Today;
    }

    public Person(string name, int birthYear)
    {
        _name = name;
        _birthDate = new DateTime(birthYear, 1, 1); 
    }

    public int Age()
    {
        int age = DateTime.Today.Year - _birthDate.Year;
        if (DateTime.Today < _birthDate.AddYears(age))
            age--;
        return age;
    }

    public void Input()
    {
        Console.Write("Введіть ім'я: ");
        _name = Console.ReadLine()!.Trim();

        Console.Write("Введіть рік народження: ");
        if (int.TryParse(Console.ReadLine(), out int year) && year >= 1900 && year <= DateTime.Today.Year)
            _birthDate = new DateTime(year, 1, 1);
        else
            _birthDate = DateTime.Today;
    }

    public void ChangeName(string newName)
    {
        if (Age() < 16)
            _name = newName;
    }

    public override string ToString()
    {
        return $"Ім'я: {Name,-15} | Рік народження: {_birthDate:yyyy} | Вік: {Age(),2} років";
    }
    public void Output() => Console.WriteLine(ToString());

    public static bool operator ==(Person? a, Person? b)
    {
        if (a is null && b is null) return true;
        if (a is null || b is null) return false;
        return string.Equals(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
    }

    public static bool operator !=(Person? a, Person? b) => !(a == b);

    public override bool Equals(object? obj)
    {
        return obj is Person p && this == p;
    }

    public override int GetHashCode()
    {
        return StringComparer.OrdinalIgnoreCase.GetHashCode(Name);
    }

    public static void RunFullDemo()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Clear();
        Console.WriteLine("=== ЗАВДАННЯ З КЛАСОМ PERSON ===\n");

        var people = new Person[6];

        Console.WriteLine("Введіть дані про 6 осіб:\n");
        for (int i = 0; i < people.Length; i++)
        {
            Console.WriteLine($"--- Особа {i + 1} ---");
            people[i] = new Person();
            people[i].Input();
            Console.WriteLine();
        }

        Console.WriteLine("=== Ім'я та вік ===");
        foreach (var p in people)
            Console.WriteLine($"{p.Name} — {p.Age()} років");

        foreach (var p in people)
        {
            if (p.Age() < 16)
                p.ChangeName("Very Young");
        }

        Console.WriteLine("\n=== Після зміни імен (молодші за 16) ===");
        foreach (var p in people)
            p.Output();

        Console.WriteLine("\n=== Особи з однаковими іменами ===");
        bool found = false;
        for (int i = 0; i < people.Length; i++)
        {
            for (int j = i + 1; j < people.Length; j++)
            {
                if (people[i] == people[j])
                {
                    Console.WriteLine($"Збіг: {people[i].Name} (особа {i + 1} та {j + 1})");
                    found = true;
                }
            }
        }

        if (!found)
            Console.WriteLine("Однакових імен не знайдено.");

        Console.WriteLine("\nДемонстрація завершена!");
    }
}