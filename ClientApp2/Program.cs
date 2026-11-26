using System;
using SalaryLibrary;

namespace ClientApp2
{
    class Program
    {
        static void Main(string[] args)
        {
            SalaryCalculator obj = new SalaryCalculator();

            double basic = obj.CalculateBasicSalary(30000);
            double allowances = obj.CalculateAllowances(basic);

            double total = basic + allowances;

            Console.WriteLine("Client Application 2");
            Console.WriteLine("Library Version: 2.0");
            Console.WriteLine("Basic Salary: " + basic);
            Console.WriteLine("Allowances: " + allowances);
            Console.WriteLine("Total Salary: " + total);

            Console.ReadKey();
        }
    }
}