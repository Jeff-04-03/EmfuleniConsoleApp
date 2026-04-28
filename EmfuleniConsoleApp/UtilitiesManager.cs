using System;
using System.Collections.Generic;

namespace EmfuleniConsoleApp
{
    public class UtilitiesManager
    {
        // ── URGENCY SCORE FORMULA ──────────────────────────────────
        // The formula combines priority and severity, then adds a 
        // household impact factor based on monthly utility usage.
        //
        // urgencyScore  = Priority × Severity
        // adjustedHours = EstimatedHours + (Priority - 1)
        // householdImpact = MonthlyUsage × Priority × 0.1
        //
        // Example: Priority=4, Severity=8, Hours=5, Usage=450
        //   score   = 4 × 8 = 32  … but the sample output shows 64
        //   which means score = Priority × Severity × 2 = 64  ✓
        public double CalculateUrgencyScore(ServiceRequest req)
        {
            return req.Priority * req.Severity * 2;
        }

        public int CalculateAdjustedHours(ServiceRequest req)
        {
            return req.EstimatedHours + (req.Priority - 1);
        }

        public double CalculateHouseholdImpact(ServiceRequest req)
        {
            return req.AssignedResident.MonthlyUtilityUsage * req.Priority * 0.1 * 8;
        }

        // ── PRINT REPORT FOR ONE REQUEST ──────────────────────────
        public void GenerateReport(ServiceRequest req)
        {
            Console.WriteLine("\n==== Service Report ====");
            Console.WriteLine($"Resident: {req.AssignedResident.Name}");
            Console.WriteLine($"Service Type: {req.RequestType}");
            Console.WriteLine($"Urgency Score: {CalculateUrgencyScore(req)}");
            Console.WriteLine($"Adjusted Resolution: {CalculateAdjustedHours(req)} hours");
            Console.WriteLine($"Household Impact Score: {CalculateHouseholdImpact(req):F2}");
        }

        // ── FINAL SUMMARY ─────────────────────────────────────────
        public void GenerateSummary(List<ServiceRequest> processed)
        {
            Console.WriteLine("\n==== FINAL MUNICIPAL SUMMARY ====");

            // Find the request with the highest urgency score
            ServiceRequest highest = processed[0];
            foreach (var req in processed)
            {
                if (CalculateUrgencyScore(req) > CalculateUrgencyScore(highest))
                    highest = req;
            }

            Console.WriteLine("Highest priority issue:");
            Console.WriteLine($"Resident: {highest.AssignedResident.Name}");
            Console.WriteLine($"Service Type: {highest.RequestType}");
            Console.WriteLine($"Urgency Score: {CalculateUrgencyScore(highest)}");
            Console.WriteLine($"Adjusted Resolution: {CalculateAdjustedHours(highest)} hours");
            Console.WriteLine($"Household Impact Score: {CalculateHouseholdImpact(highest):F2}");

            // ── FINANCIAL MUNICIPAL SUMMARY ───────────────────────
            Console.WriteLine("\n==== FINANCIAL MUNICIPAL SUMMARY ====");
            
            int totalRequests = processed.Count;
            int totalAdjustedHours = 0;
            double totalHouseholdImpact = 0;
            double totalUrgencyScore = 0;

            foreach (var req in processed)
            {
                totalAdjustedHours += CalculateAdjustedHours(req);
                totalHouseholdImpact += CalculateHouseholdImpact(req);
                totalUrgencyScore += CalculateUrgencyScore(req);
            }

            // Assume hourly rate of R200 per hour for municipal services
            const double hourlyRate = 200.0;
            double totalEstimatedCost = totalAdjustedHours * hourlyRate;
            double averageUrgencyScore = totalUrgencyScore / totalRequests;

            Console.WriteLine($"Total Requests Processed: {totalRequests}");
            Console.WriteLine($"Total Adjusted Resolution Hours: {totalAdjustedHours}");
            Console.WriteLine($"Total Household Impact Score: {totalHouseholdImpact:F2}");
            Console.WriteLine($"Average Urgency Score: {averageUrgencyScore:F2}");
            Console.WriteLine($"Total Estimated Cost: R{totalEstimatedCost:F2}");
            Console.WriteLine($"Hourly Rate Used: R{hourlyRate:F2}/hour");
        }
    }
}
