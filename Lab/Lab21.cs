namespace ConsoleApp1.Lab;
using System;
public static class Arithmetic{
    public static void Run(){
        Console.Write("Enter first number: ");
        int num1 = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter second number: ");
        int num2 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Arithmetic Operations");
        Console.WriteLine("1. Addition");
        Console.WriteLine("2. Subtraction");
        Console.WriteLine("3. Multiplication");
        Console.WriteLine("4. Division");
        Console.Write("Enter your choice: ");
        int choice = Convert.ToInt32(Console.ReadLine());
        switch (choice){
            case 1:
                Console.WriteLine("Addition: " + (num1 + num2));
                break;
            case 2:
                Console.WriteLine("Subtraction: " + (num1 - num2));
                break;
            case 3:
                Console.WriteLine("Multiplication: " + (num1 * num2));
                break;
            case 4:
                Console.WriteLine("Division: " + (num1 / num2));
                break;
        }
    }
}

