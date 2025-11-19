using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ST10281011_PROG7312_POE_PART_2.Models
{
    public class ReportIssues
    {
        //public int Id { get; set; }

        public Guid UniqueId { get; set; } = Guid.NewGuid();


        [Required(ErrorMessage = "Location is required.")]
        [MinLength(5, ErrorMessage = "Location must be at least 5 characters.")]
        public string Location { get; set; }

        [Required(ErrorMessage = "Category is required.")]
        public string Category { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(100, MinimumLength = 25, ErrorMessage = "Description must be 25-100 characters.")]
        public string Description { get; set; }

        public IFormFile? FileUpload { get; set; }
        public string? FilePath { get; set; }
        public DateTime DateTime { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Priority Level is required.")]
        public string PriorityLevel { get; set; }

        public string Status { get; set; } = "Pending";
    }
}
