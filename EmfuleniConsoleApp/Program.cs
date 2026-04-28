using System;
using System.Collections.Generic;

namespace EmfuleniConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            UtilitiesManager manager = new UtilitiesManager();
            List<Resident> residents = new List<Resident>();
            List<ServiceRequest> requests = new List<ServiceRequest>();

            Console.WriteLine("=== Welcome to Emfuleni Municipality Service Desk ===");

            // ── STEP 1: Capture residents ──────────────────────────
            Console.Write("How many residents do you want to register? ");
            int residentCount = int.Parse(Console.ReadLine());

            for (int i = 0; i < residentCount; i++)
            {
                Console.WriteLine($"\n--- Resident {i + 1} ---");

                Console.Write("Name: ");
                string name = Console.ReadLine();

                Console.Write("Address: ");
                string address = Console.ReadLine();

                Console.Write("Account Number: ");
                string account = Console.ReadLine();

                Console.Write("Monthly Utility Usage (kWh or litres): ");
                double usage = double.Parse(Console.ReadLine());

                // Create a Resident object and add it to the list
                residents.Add(new Resident(name, address, account, usage));
            }

            // ── STEP 2: Capture service requests ──────────────────
            Console.Write("\nHow many service requests do you want to log? ");
            int requestCount = int.Parse(Console.ReadLine());

            for (int i = 0; i < requestCount; i++)
            {
                Console.WriteLine($"\nService Request {i + 1}");

                // Show residents so user can pick one by number
                Console.Write($"Select resident by number (1 to {residents.Count}): ");
                int residentIndex = int.Parse(Console.ReadLine()) - 1;
                Resident chosen = residents[residentIndex];

                Console.Write("Request Type (e.g., Water Outage, Burst Pipe): ");
                string type = Console.ReadLine();

                // Validate priority 1-5
                int priority = 0;
                do
                {
                    Console.Write("Priority Level (1-5): ");
                    int.TryParse(Console.ReadLine(), out priority);
                } while (priority < 1 || priority > 5);

                // Validate severity 1-10
                int severity = 0;
                do
                {
                    Console.Write("Severity Level (1-10): ");
                    int.TryParse(Console.ReadLine(), out severity);
                } while (severity < 1 || severity > 10);

                Console.Write("Estimated Resolution Hours: ");
                int hours = int.Parse(Console.ReadLine());

                requests.Add(new ServiceRequest(chosen, type, priority, severity, hours));
            }

            // ── STEP 3: Display queue with urgency scores ──────────
            Console.WriteLine("\n--- Pending Service Queue ---");
            for (int i = 0; i < requests.Count; i++)
            {
                double score = manager.CalculateUrgencyScore(requests[i]);
                Console.WriteLine($"[{i + 1}] {requests[i].RequestType} " +
                                  $"| Resident: {requests[i].AssignedResident.Name} " +
                                  $"| Urgency: {score}");
            }

            // ── STEP 4 & 5: Process requests interactively ─────────
            List<ServiceRequest> processed = new List<ServiceRequest>();

            while (requests.Count > 0)
            {
                Console.Write("\nEnter request number to process (or 0 to finish): ");
                int choice = int.Parse(Console.ReadLine());

                if (choice == 0) break;
                if (choice < 1 || choice > requests.Count) continue;

                ServiceRequest selected = requests[choice - 1];
                manager.GenerateReport(selected);

                selected.IsProcessed = true;
                processed.Add(selected);
                requests.RemoveAt(choice - 1);
            }

            // ── STEP 6: Final summary ──────────────────────────────
            if (processed.Count > 0)
                manager.GenerateSummary(processed);

            Console.WriteLine("\nThank you for using the Emfuleni Municipality Service Desk.");
            Console.ReadKey();
        }
    }
}
