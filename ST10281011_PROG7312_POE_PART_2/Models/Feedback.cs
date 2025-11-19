using System.ComponentModel.DataAnnotations;

namespace ST10281011_PROG7312_POE_PART_2.Models
{
    public class Feedback
    {
        public string? CategorySuggestions { get; set; }

        [Required(ErrorMessage = "Please rate our services.")]
        public string Rating { get; set; }
        public string? Suggestions { get; set; }
        public DateTime DateTimeSubmitted { get; set; }
    }
}
