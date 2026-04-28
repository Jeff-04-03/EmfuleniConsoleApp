using System;

namespace EmfuleniConsoleApp
{
    public class ServiceRequest
    {
        public Resident AssignedResident { get; set; }
        public string RequestType { get; set; }
        public int Priority { get; set; }
        public int Severity { get; set; }
        public int EstimatedHours { get; set; }
        public bool IsProcessed { get; set; }

        public ServiceRequest(Resident resident, string requestType, 
                             int priority, int severity, int estimatedHours)
        {
            AssignedResident = resident;
            RequestType = requestType;
            Priority = priority;
            Severity = severity;
            EstimatedHours = estimatedHours;
            IsProcessed = false;
        }
    }
}
