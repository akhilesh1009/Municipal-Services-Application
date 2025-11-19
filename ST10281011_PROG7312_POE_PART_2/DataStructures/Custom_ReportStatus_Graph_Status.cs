using ST10281011_PROG7312_POE_PART_2.Models;

namespace ST10281011_PROG7312_POE_PART_2.DataStructures
{
    // Custom graph structure used to manage and transition between report statuses
    public class Custom_ReportStatus_Graph_Status
    {
        // Dictionary representing directed edges between statuses
        // Example: "Pending" → "In Review" → "Completed"
        private Dictionary<string, string> statusFlow;

        public Custom_ReportStatus_Graph_Status()
        {
            statusFlow = new Dictionary<string, string>
            {
                { "Pending", "In Review" },
                { "In Review", "Completed" }
            };
        }

        // Returns the next logical status in the flow
        public string GetNextStatus(string currentStatus)
        {
            if (statusFlow.ContainsKey(currentStatus))
            {
                return statusFlow[currentStatus];
            }
            return currentStatus;
        }

        // Updates report statuses based on elapsed time
        public void AutoUpdateStatuses(List<ReportIssues> reports)
        {
            foreach (var report in reports)
            {
                TimeSpan elapsed = DateTime.Now - report.DateTime;

                if (elapsed.TotalSeconds > 35)
                {
                    report.Status = "Completed";
                }
                else if (elapsed.TotalSeconds > 15)
                {
                    report.Status = "In Review";
                }
                else
                {
                    report.Status = "Pending";
                }
            }
        }
    }
}

//References
//GeeksforGeeks, 2025. Representation of Graph [Online] 
//Available at: https://www.geeksforgeeks.org/dsa/graph-and-its-representations/
// Accessed [05 November 2025].
