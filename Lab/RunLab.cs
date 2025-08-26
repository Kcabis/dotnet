namespace ConsoleApp1.Lab;

public static class RunLab
{
    public static void RunLab1()
    {
        Lab.RunLab1();

    }
    public static void RunLab2()
    {
        Write.RunLab2();
    }
    public static void RunLab21()
    {
        Arithmetic.Run();
    }
    public static void RunLab3()
    {
        Addition add = new Addition();
        add.Run();
    }
    public static void RunLab51()
    {
        Animal myAnimal = new Animal();
        myAnimal.Eat();
        Dog myDog = new Dog();
        myDog.Eat();
        myDog.MakeSound();
    }
    public static void RunLab4()
    {
        // Placeholder for future lab 4 implementation
        Product myProduct1 = new Product();
        myProduct1.DisplayProduct();
        Product myProduct2 = new Product("Laptop", "Electronics", 999.99, 10);
        myProduct2.DisplayProduct();
    }
    // public static void RunLab52()
    // {
    //     Car myCar = new Car(15, "Rolls royce");

    //     myCar.Start();           // overridden start
    //     myCar.PlayMusic();
    //     myCar.Drive();
    //     myCar.Honk();
    //     myCar.Stop();

    // }
    // public static void RunLab53()
    // {
    //     Car car = new Car("Audi");
    //     car.Start();
    //     car.Drive();
    //     car.OpenTrunk();
    //     car.Stop();
    //     Console.WriteLine();
    //     Bike bike = new Bike("Honda");
    //     bike.Start();
    //     bike.KickStart();
    //     bike.Ride();
    //     bike.Stop();
    //     Console.WriteLine();
    //     Truck truck = new Truck("Volvo");
    //     truck.Start();
    //     truck.LoadCargo();
    //     truck.DeliverGoods();
    //     truck.Refuel();
    //     truck.Stop();
    // }
    public static void RunLab54()
    {
        Phone phone = new();
        phone.RecordVideo();
        phone.TakePicture();
        phone.PlayMovie();
        phone.PlayMusic();
    }
    public static void RunLab55()
    {
        SmartWatch smartwatch = new();
        smartwatch.PowerOn();
        smartwatch.TrackSteps();
        smartwatch.MeasureHeartRate();
        smartwatch.ReceiveCall();
        smartwatch.ShowMessage();
        smartwatch.PowerOff();
    }

    public static void RunLab56()
    {
        {
            try
            {
                Fraction f1 = new Fraction(12, 34);
                Fraction f2 = new Fraction(45, 82);
                Fraction result = f1 + f2;
                Console.WriteLine($"Addition: {result}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error: " + ex.Message);
            }
        }
    }


    public static void RunLab61()
    {
        // Placeholder for future lab 61 implementation
        // Example: Console.WriteLine("Running Lab 61...");
        Printer p = new Printer();
        Console.WriteLine(p.Display());
        Console.WriteLine(p.Display("Ramkumar Failed"));
        Console.WriteLine(p.Display("what ? What are you talking about?", 4));
    }
    public static void RunLab62()
    {
        Vehicle v = new Vehicle();
        Bike b = new Bike();
        Vehicle b2 = new Bike();
        Car c = new Car();
        Vehicle c2 = new Car();

        Console.WriteLine(v.StartEngine());
        Console.WriteLine(b.StartEngine());
        Console.WriteLine(b2.StartEngine());
        Console.WriteLine(c.StartEngine());
        Console.WriteLine(c2.StartEngine());
    }

    public static void RunLab7()
    {
        Func<int, int, int> operation;
        operation = Calculator.Add;
        int addresult = operation(15, 120);
        Console.WriteLine($"Addition result = {addresult}");

        operation = Calculator.Subtract;
        int subtractresult = operation(120, 225);
        Console.WriteLine($"Subtraction result = {subtractresult}");

        operation = Calculator.Multiply;
        int multiplyresult = operation(101, 215);
        Console.WriteLine($"Multiplication result = {multiplyresult}");

        operation = Calculator.Divide;
        int divisionresult = operation(220, 5);
        Console.WriteLine($"Division result = {divisionresult}");
    }
    public
    static void RunLab71()
    {
        Linq.LinqJoin();
    }
    public static void RunLab72()
    {
        AdoDatabase.AllOperations();
    }

}