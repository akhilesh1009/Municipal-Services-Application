using System;
using System.Collections.Generic;
using ST10281011_PROG7312_POE_PART_2.Models;

namespace ST10281011_PROG7312_POE_PART_2.DataStructures
{
    // Custom graph structure used to organise ReportIssues based on priority levels
    public class Custom_ReportIssues_Graphs
    {

        // Adjacency list representing the graph:
        // Each priority level (e.g., High, Medium, Low) is connected to a list of related ReportIssues
        private Dictionary<string, List<ReportIssues>> adjacencyList;

        public Custom_ReportIssues_Graphs()
        {
            adjacencyList = new Dictionary<string, List<ReportIssues>>
            {
                { "High", new List<ReportIssues>() },
                { "Medium", new List<ReportIssues>() },
                { "Low", new List<ReportIssues>() }
            };
        }

        // Adds a new report to its corresponding priority node in the graph
        public void AddReport(ReportIssues report)
        {
            if (report == null || string.IsNullOrWhiteSpace(report.PriorityLevel))
            {
                return;
            }

            if (adjacencyList.ContainsKey(report.PriorityLevel))
            {
                adjacencyList[report.PriorityLevel].Add(report);
            }
            else
            {
                adjacencyList[report.PriorityLevel] = new List<ReportIssues> { report };
            }
        }

        // Retrieves all reports associated with a specific priority level
        public List<ReportIssues> GetReportsByPriority(string priority)
        {
            if (adjacencyList.ContainsKey(priority))
            {
                return adjacencyList[priority];
            }

            return new List<ReportIssues>();
        }

        // Returns a list of all priority levels(graph nodes)
        public List<string> GetAllPriorities()
        {
            return new List<string>(adjacencyList.Keys);
        }
    }
}

//References
//GeeksforGeeks, 2025. Representation of Graph [Online] 
//Available at: https://www.geeksforgeeks.org/dsa/graph-and-its-representations/
// Accessed [05 November 2025].
