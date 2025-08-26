namespace ConsoleApp1.Lab;
using System;
// class Program
// {
//     static void Main(string[] args)
//     {
//         Printer p = new Printer();
//         Console.WriteLine(p.Display());
//         Console.WriteLine(p.Display("Ramkumar Failed"));
//         Console.WriteLine(p.Display("what ? What are you talking about?", 4));
//     }
// }
class Printer
{
    public string Display() {
        return "No such message to be displayed";
    }
    public string Display(string message) {
        return message;
    }
    public string Display(string message, int times) {
        string result = "";
        for (int i = 0; i < times; i++)
        {
            result += message + "\n";
        }
        return result;
    }
}
