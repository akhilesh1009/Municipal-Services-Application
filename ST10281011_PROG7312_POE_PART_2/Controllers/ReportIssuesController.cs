using Microsoft.AspNetCore.Mvc;
using ST10281011_PROG7312_POE_PART_2.DataStructures;
using ST10281011_PROG7312_POE_PART_2.Models;

namespace ST10281011_PROG7312_POE_PART_2.Controllers
{
    public class ReportIssuesController : Controller
    {
        private static Custom_ReportIssues_LinkedList _ReportedIssues = new Custom_ReportIssues_LinkedList();
        private static Custom_Feedback_LinkedList _Feedback = new Custom_Feedback_LinkedList();
        public static Custom_ReportIssues_AVLTree _ReportedIssuesAVL = new Custom_ReportIssues_AVLTree();

        public static object ReportedIssuesBST { get; internal set; }

        [HttpGet]
        public IActionResult ReportIssues()
        {
            return View();
        }


        [HttpPost]
        public IActionResult ReportIssues(ReportIssues model)
        {
            var locationError = Validation.ReportFormValidation.ValidateLocation(model.Location);
            if (locationError != null)
            {
                ModelState.AddModelError("Location", locationError);
            }

            var categoryError = Validation.ReportFormValidation.ValidateCategory(model.Category);
            if (categoryError != null)
            {
                ModelState.AddModelError("Category", categoryError);
            }

            var descriptionError = Validation.ReportFormValidation.ValidateDescription(model.Description);
            if (descriptionError != null)
            {
                ModelState.AddModelError("Description", descriptionError);
            }

            var fileError = Validation.ReportFormValidation.ValidateFile(model.FileUpload);
            if (fileError != null)
            {
                ModelState.AddModelError("FileUpload", fileError);
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.FileUpload != null && model.FileUpload.Length > 0)
            {
                var fileName = Path.GetFileName(model.FileUpload.FileName);
                var filePath = Path.Combine("wwwroot/uploads", fileName);

                Directory.CreateDirectory("wwwroot/uploads");

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    model.FileUpload.CopyTo(stream);
                }

                model.FilePath = "/uploads/" + fileName;
            }
            else
            {
                model.FilePath = null;
            }

            var priorityError = Validation.ReportFormValidation.ValidatePriority(model.PriorityLevel);
            if (priorityError != null)
            {
                ModelState.AddModelError("PriorityLevel", priorityError);
            }


            _ReportedIssues.Add(model); // addid to the linked list
            _ReportedIssuesAVL.Insert(model); //added to the AVL tree
            ViewBag.SuccessMessage = "Report was successfully submitted.";
            ModelState.Clear();
            return View();
        }

        [HttpGet]
        public IActionResult Feedback()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Feedback(Feedback model)
        {
            if (!ModelState.IsValid)
            {
                return View(model); // show validation errors
            }

            // Add to linked list
            _Feedback.Add(model);

            // Show success message on the same page
            ViewBag.SuccessMessage = "Thank you for your feedback!";
            ModelState.Clear();
            return View();
        }
    }
}
