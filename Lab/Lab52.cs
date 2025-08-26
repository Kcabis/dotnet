// namespace ConsoleApp1.Lab;
// using System;

// // Base class
// public class Engine
// {
//     public virtual void Start()
//     {
//         Console.WriteLine("Engine is starting...");
//     }
//     public void Stop()
//     {
//         Console.WriteLine("Engine is shutting down.");
//     }
// }
// public class Radio : Engine // Derived from Engine
// {
//     public int Volume { get; set; }

//     public Radio(int volume)
//     {
//         Volume = volume;
//     }

//     public void PlayMusic()
//     {
//         Console.WriteLine($"Radio is playing music at volume {Volume}.");
//     }
// }
// // Derived from Radio (Multilevel Inheritance)
// public class Car : Radio
// {
//     public string Model { get; set; }
//     public Car(int volume, string model) : base(volume)
//     {
//         Model = model;
//     }
//     public void Drive()
//     {
//         Console.WriteLine($"The super {Model} is now driving all the way.");
//     }
//     public void Honk()
//     {
//         Console.WriteLine("The car honks as : Beep Beep Beep!");
//     }
//     // Overriding base method
//     public override void Start()
//     {
//         Console.WriteLine($"Getting started with {Model}");
//     }
// }
