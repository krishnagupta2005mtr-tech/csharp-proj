
using System;

namespace TaxLibrary
{
    public class TaxCalculator
    {
        // Calculate tax using Old Tax Regime
        public decimal CalculateOldRegimeTax(decimal income)
        {
            if (income < 0)
                throw new ArgumentException("Income cannot be negative.");

            decimal tax = 0;

            if (income > 250000)
                tax += Math.Min(income, 500000) - 250000 > 0
                    ? (Math.Min(income, 500000) - 250000) * 0.05m : 0;

            if (income > 500000)
                tax += (Math.Min(income, 1000000) - 500000) * 0.20m;

            if (income > 1000000)
                tax += (income - 1000000) * 0.30m;

            return tax;
        }

        // Calculate tax using New Tax Regime
        public decimal CalculateNewRegimeTax(decimal income)
        {
            if (income < 0)
                throw new ArgumentException("Income cannot be negative.");

            decimal tax = 0;

            if (income > 400000)
                tax += (Math.Min(income, 800000) - 400000) * 0.05m;

            if (income > 800000)
                tax += (Math.Min(income, 1200000) - 800000) * 0.10m;

            if (income > 1200000)
                tax += (Math.Min(income, 1600000) - 1200000) * 0.15m;

            if (income > 1600000)
                tax += (Math.Min(income, 2000000) - 1600000) * 0.20m;

            if (income > 2000000)
                tax += (Math.Min(income, 2400000) - 2000000) * 0.25m;

            if (income > 2400000)
                tax += (income - 2400000) * 0.30m;

            return tax;
        }
    }
}
