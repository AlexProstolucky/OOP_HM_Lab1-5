using System;

namespace OOP_Project.Models.Lab5;

public class Cat
{
    public string Name { get; init; }

    public Gender Gender { get; init; }

    private double _energy;

    public static readonly double MaxEnergy = 20.0;
    public static readonly double MinEnergy = 0.0;
    public static readonly double SleepEnergyGain = 10.0;
    public static readonly double JumpEnergyDrain = 0.5;

    public double Energy
    {
        get => _energy;
        private set
        {
            if (value < MinEnergy)
                throw new InvalidOperationException("Not enough energy to jump");

            _energy = value > MaxEnergy ? MaxEnergy : value;
        }
    }

    public Cat(string name, Gender gender)
    {
        Name = name;
        Gender = gender;
        Energy = MaxEnergy; 
    }

    public void Jump()
    {
        Energy -= JumpEnergyDrain; 
    }

    public void Sleep()
    {
        Energy += SleepEnergyGain;
    }

    public override string ToString()
    {
        return $"Кіт: {Name}, Стать: {Gender}, Енергія: {Energy:F1}/{MaxEnergy}";
    }
}