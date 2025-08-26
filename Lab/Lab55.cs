namespace ConsoleApp1.Lab;
using System;
// class Program
// {
//     static void Main(string[] args)
//     {
//         SmartWatch smartwatch = new();
//         smartwatch.PowerOn();
//         smartwatch.TrackSteps();
//         smartwatch.MeasureHeartRate();
//         smartwatch.ReceiveCall();
//         smartwatch.ShowMessage();
//         smartwatch.PowerOff();
//     }
// }
public class Device
{
    public void PowerOn()
    {
        Console.WriteLine("Power turned on");
    }
    public void PowerOff()
    {
        Console.WriteLine("Power turned off");
    }
}
public interface INotificationReceiver
{
    void ReceiveCall();
    void ShowMessage();
}
public interface IFitnessTracker
{
    void MeasureHeartRate();
    void TrackSteps();
}
public class SmartWatch : Device, IFitnessTracker, INotificationReceiver
{
    public void TrackSteps()
    {
        Console.WriteLine("Currently tracking your steps....");
    }
    public void MeasureHeartRate()
    {
        Console.WriteLine("Currenlty meausring heart rate....");
    }
    public void ReceiveCall()
    {
        Console.WriteLine("Receiving a call....");
    }
    public void ShowMessage()
    {
        Console.WriteLine("Displaying messages....");
    }
}
