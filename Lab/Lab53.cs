// namespace ConsoleApp1.Lab;
// using System;
// public class Vehicle // Base Class
// {
//     public string Brand { get; set; }

//     public Vehicle(string brand)
//     {
//         Brand = brand;
//     }
//     public void Start()
//     {
//         Console.WriteLine($"{Brand} vehicle is starting...");
//     }
//     public void Stop()
//     {
//         Console.WriteLine($"{Brand} vehicle is stopping.");
//     }
//     public void Refuel()
//     {
//         Console.WriteLine($"{Brand} vehicle is refueling.");
//     }
// }
// // Derived Class 1
// public class Car : Vehicle
// {
//     public Car(string brand) : base(brand) { }

//     public void Drive()
//     {
//         Console.WriteLine($"{Brand} car is driving on the road.");
//     }

//     public void OpenTrunk()
//     {
//         Console.WriteLine($"{Brand} car trunk is open.");
//     }
// }
// // Derived Class 2
// public class Bike : Vehicle
// {
//     public Bike(string brand) : base(brand) { }

//     public void Ride()
//     {
//         Console.WriteLine($"{Brand} bike is being ridden.");
//     }

//     public void KickStart()
//     {
//         Console.WriteLine($"{Brand} bike kick-started.");
//     }
// }
// // Derived Class 3
// public class Truck : Vehicle
// {
//     public Truck(string brand) : base(brand) { }

//     public void LoadCargo()
//     {
//         Console.WriteLine($"{Brand} truck is loading cargo.");
//     }
//     public void DeliverGoods()
//     {
//         Console.WriteLine($"{Brand} truck is delivering goods.");
//     }
// }
