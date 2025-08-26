namespace ConsoleApp1.Lab;
using System;
// class Program
// {
//     static void Main(string[] args)
//     {
//         Vehicle v = new Vehicle();
//         Bike b = new Bike();
//         Vehicle b2 = new Bike();
//         Car c = new Car();
//         Vehicle c2 = new Car();

//         Console.WriteLine(v.StartEngine());
//         Console.WriteLine(b.StartEngine());
//         Console.WriteLine(b2.StartEngine());
//         Console.WriteLine(c.StartEngine());
//         Console.WriteLine(c2.StartEngine());
//     }
// }

class Vehicle{
    public virtual string StartEngine(){
        return "Vehicle engine started";
    }
}
class Car : Vehicle{
    public override string StartEngine(){
        return "Car Engine started";
    }
}
class Bike : Vehicle{
    public new string StartEngine(){
        return "Bike Engine started";
    }
}
