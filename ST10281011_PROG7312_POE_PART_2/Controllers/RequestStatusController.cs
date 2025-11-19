using Microsoft.AspNetCore.Mvc;
using ST10281011_PROG7312_POE_PART_2.DataStructures;
using ST10281011_PROG7312_POE_PART_2.Models;
using System.Collections.Generic;
using System.Linq;

namespace ST10281011_PROG7312_POE_PART_2.Controllers
{
    public class RequestStatusController : Controller
    {
        private static Custom_ReportIssues_Graphs _ReportedIssuesGraph = new Custom_ReportIssues_Graphs(); // organise ReportIssues based on priority levels
        private static Custom_ReportStatus_Graph_Status _StatusGraph = new Custom_ReportStatus_Graph_Status(); // organise ReportIssues based on Status
        private static Custom_ReportIssues_Heap _ReportedIssuesHeap = new Custom_ReportIssues_Heap(); // organise ReportIssues based on date


        // Displays all reported issues, applies filtering, sorting, and status updates
        [HttpGet]
        public IActionResult RequestStatus(string sortOption, string filterStatus)
        {
            // Get all reports from BST
            var allReports = ReportIssuesController._ReportedIssuesAVL.GetAllInOrder();

            _StatusGraph.AutoUpdateStatuses(allReports);

            _ReportedIssuesGraph = new Custom_ReportIssues_Graphs();
            _ReportedIssuesHeap = new Custom_ReportIssues_Heap();

            // Populate graph and heap
            foreach (var report in allReports)
            {
                _ReportedIssuesGraph.AddReport(report);
                _ReportedIssuesHeap.Insert(report);
            }

            if (!string.IsNullOrEmpty(filterStatus) && filterStatus != "All")
            {
                allReports = allReports
                    .Where(r => r.Status.Equals(filterStatus, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }


            // Apply sorting based on dropdown
            List<ReportIssues> sortedReports = allReports;

            switch (sortOption)
            {
                case "HighToLow":
                    {
                        sortedReports = OrganiseByPriority(sortOption);
                        break;
                    }

                case "LowToHigh":
                    {
                        sortedReports = OrganiseByPriority(sortOption);
                        break;
                    }

                case "NewestFirst":
                    {
                        sortedReports = OrganiseByDate(sortOption);
                        break;
                    }

                case "OldestFirst":
                    {
                        sortedReports = OrganiseByDate(sortOption);
                        break;
                    }

                default:
                    {
                        // Default = unsorted (BST order)
                        break;
                    }
            }

            ViewBag.SortOption = sortOption;
            return View(sortedReports);
        }

        // Organises reports by their priority level (High, Medium, Low)
        private List<ReportIssues> OrganiseByPriority(string sortOption)
        {
            List<string> priorityOrder = sortOption == "HighToLow" ? new List<string> { "High", "Medium", "Low" }: new List<string> { "Low", "Medium", "High" };

            var sortedReports = new List<ReportIssues>();

            foreach (var priority in priorityOrder)
            {
                var reports = _ReportedIssuesGraph.GetReportsByPriority(priority).OrderByDescending(r => r.DateTime).ToList();

                sortedReports.AddRange(reports);
            }

            return sortedReports;
        }

        // Organises reports by their submission date (Newest or Oldest first)
        private List<ReportIssues> OrganiseByDate(string sortOption)
        {
            var sortedReports = _ReportedIssuesHeap.GetSortedReports();

            if (sortOption == "OldestFirst")
            {
                sortedReports.Reverse(); // heap gives newest first
            }

            return sortedReports;
        }


        // Provides live updates to report statuses
        [HttpGet]
        public JsonResult RefreshStatuses()
        {
            var allReports = ReportIssuesController._ReportedIssuesAVL.GetAllInOrder();

            // Update their statuses dynamically
            _StatusGraph.AutoUpdateStatuses(allReports);

            // Return only the IDs + new statuses
            var updatedStatuses = allReports.Select(r => new
            {
                id = r.UniqueId,
                status = r.Status
            });

            return Json(updatedStatuses);
        }
    }
}
