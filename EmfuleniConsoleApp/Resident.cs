using System;

namespace EmfuleniConsoleApp
{
    // This class is a blueprint for a resident
    // Think of it like a form you fill in at the municipality office
    public class Resident
    {
        // Properties — the pieces of information we store
        public string Name { get; set; }
        public string Address { get; set; }
        public string AccountNumber { get; set; }
        public double MonthlyUtilityUsage { get; set; }  // in kWh or litres

        // Constructor — called when we write: new Resident(...)
        // It fills in all the details at once
        public Resident(string name, string address, 
                        string accountNumber, double monthlyUsage)
        {
            Name = name;
            Address = address;
            AccountNumber = accountNumber;
            MonthlyUtilityUsage = monthlyUsage;
        }

        // Override ToString so we can print resident info easily
        public override string ToString()
        {
            return $"Name: {Name} | Address: {Address} | Account: {AccountNumber}";
        }
    }
}
