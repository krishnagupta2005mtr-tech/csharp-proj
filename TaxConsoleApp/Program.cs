
using System;
using TaxLibrary;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter Employee Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Annual Income: ");
        decimal income = Convert.ToDecimal(Console.ReadLine());

        TaxCalculator calculator = new TaxCalculator();

        decimal oldTax = calculator.CalculateOldRegimeTax(income);
        decimal newTax = calculator.CalculateNewRegimeTax(income);

        Console.WriteLine("\n--- Employee Tax Details ---");

        Console.WriteLine("Employee Name: " + name);
        Console.WriteLine("Annual Income: " + income);

        Console.WriteLine("Old Regime Tax: " + oldTax);
        Console.WriteLine("New Regime Tax: " + newTax);

        Console.ReadKey();
    }
}
