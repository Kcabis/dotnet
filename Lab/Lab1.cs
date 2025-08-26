namespace ConsoleApp1.Lab;
using System;
public static class Lab{
   public static void RunLab1(){
       Console.WriteLine("Enter username:");
       string name = Console.ReadLine() ?? string.Empty;
       Console.WriteLine("Enter your age:");
       int age = Convert.ToInt32(Console.ReadLine());
       Console.WriteLine($"Hello, {name}! You are {age} years old.");
       Console.Write("Enter your name: ");      
       Console.WriteLine("Output: " + Convert.ToChar(Console.Read()));
   }
}

