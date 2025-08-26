namespace ConsoleApp1.Lab;
using System;
// class Program
// {
//     static void Main(string[] args)
//     {
//         try
//         {
//             Fraction f1 = new Fraction(12, 34);
//             Fraction f2 = new Fraction(45, 82); 
//             Fraction result = f1 + f2;
//             Console.WriteLine($"Addition: {result}");
//         }
//         catch (DivideByZeroException ex)
//         {
//             Console.WriteLine("Error: " + ex.Message);
//         }
//         catch (Exception ex)
//         {
//             Console.WriteLine("Unexpected error: " + ex.Message);
//         }
//     }
// }

public class Fraction
{
    public int Numerator { get; }
    public int Denominator { get; }

    public Fraction(int numerator, int denominator)
    {
        if (denominator == 0)
            throw new DivideByZeroException("Denominator cannot be zero.");

        Numerator = numerator;
        Denominator = denominator;
    }

    // Operator Overloading: Addition
    public static Fraction operator +(Fraction a, Fraction b)
    {
        int num = (a.Numerator * b.Denominator) + (b.Numerator * a.Denominator);
        int den = a.Denominator * b.Denominator;
        return new Fraction(num, den);
    }

    // ToString override for easy display
    public override string ToString()
    {
        return $"{Numerator}/{Denominator}";
    }
}
