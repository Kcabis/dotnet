namespace ConsoleApp1.Lab;
using System;
public class Addition
{
    public void Run()
    {
        Console.WriteLine(Add());
        Console.WriteLine(Add(27));
        Console.WriteLine(Add(10, 25));
        Console.WriteLine(Add(12, 16, 37));
    }
    public string Add(){
        return "No numbers were provided as input for additoin";
    }
    public string Add(int x){
        return "Need of at least two numbers for addition";
    }
    public string Add(int x, int y)
    {
        int result = x + y;
        return $"Sum of {x} and {y} = {result}";
    }
    public string Add(int x, int y, int z)
    {
        int result = x + y + z;
        return $"Sum of {x}, {y} and {z} = {result}";
    }
}
// class Program
// {
//     static void Main(string[] args)
//     {
//         Addition add = new Addition();
//         add.Run();
//     }
// }
