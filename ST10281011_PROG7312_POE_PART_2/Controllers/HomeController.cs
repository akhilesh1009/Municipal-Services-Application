using Microsoft.AspNetCore.Mvc;
using ST10281011_PROG7312_POE_PART_2.DataStructures;
using ST10281011_PROG7312_POE_PART_2.Models;
using System.Diagnostics;

namespace ST10281011_PROG7312_POE_PART_2.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private static Custom_ReportIssues_LinkedList IssueList = new Custom_ReportIssues_LinkedList();

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }


        [HttpGet]
        public IActionResult ServiceStatus()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
