using System;

namespace SalaryLibrary
{
    public class SalaryCalculator
    {
        public double CalculateBasicSalary(double salary)
        {
            return salary;
        }

        public double CalculateAllowances(double basicSalary)
        {
            double hra = basicSalary * 0.20;
            double da = basicSalary * 0.10;

            return hra + da;
        }
    }
}