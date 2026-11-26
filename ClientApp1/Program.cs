using System;
using SalaryLibrary;

namespace ClientApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            SalaryCalculator obj = new SalaryCalculator();

            double basic = obj.CalculateBasicSalary(30000);

            Console.WriteLine("Client Application 1");
            Console.WriteLine("Library Version: 1.0");
            Console.WriteLine("Basic Salary: " + basic);

            Console.ReadKey();
        }
    }
}