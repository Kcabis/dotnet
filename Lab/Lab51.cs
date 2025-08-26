namespace ConsoleApp1.Lab;
using System;

public class Animal
{
    public void Eat()
    {
        Console.WriteLine(" The Animal is Eating");
    }
}
public class Dog: Animal{
    public void MakeSound()
    {
        Console.WriteLine("The dog is Barking");
    }
}
