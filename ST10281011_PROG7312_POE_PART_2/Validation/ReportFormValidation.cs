namespace ST10281011_PROG7312_POE_PART_2.Validation
{
    public class ReportFormValidation
    {
        public static string ValidateLocation(string input)
        {
            if (string.IsNullOrWhiteSpace(input) || input.Length < 5)
            {
                return "Location must be at least 5 characters long.";
            }
                

            if (!input.Any(char.IsLetterOrDigit))
            {
                return "Location must contain at least one letter or number.";
            }
              
            char[] allowedPunctuation = { ',', '.', '-', '/' };
            var invalidChars = input
                .Where(c => !(char.IsLetterOrDigit(c) || char.IsWhiteSpace(c) || allowedPunctuation.Contains(c))).Distinct().ToArray();

            if (invalidChars.Any())
            {
                return $"Invalid character(s) found: {string.Join(", ", invalidChars)}";
            }

            return null;
        }

        public static string ValidateCategory(string selectedCategory)
        {
            if (string.IsNullOrWhiteSpace(selectedCategory) || selectedCategory == "-- Select a category --")
            {
                return "Please select a valid category.";
            }

            return null;
        }

        public static string ValidateDescription(string description, int minChars = 25, int maxChars = 100)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                return "Description is required.";
            }

            if (description.Length < minChars)
            {
                return $"Description must be at least {minChars} characters.";
            }

            if (description.Length > maxChars)
            {
                return $"Description cannot be more than {maxChars} characters.";
            }

            return null;
        }


        public static string ValidateFile(IFormFile file)
        {
            if (file == null)
            {
                return null;
            }

            string[] allowedExtensions = { ".pdf", ".docx", ".png", ".jpeg", ".jpg" };
            long maxFileSize = 3 * 1024 * 1024;

            string extension = Path.GetExtension(file.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                return $"Invalid file type. Allowed types: {string.Join(", ", allowedExtensions)}";
            }

            if (file.Length > maxFileSize)
            {
                return "File size exceeds the 3 MB limit.";
            }

            return null;
        }

        public static string ValidatePriority(string priorityLevel)
        {
            if (string.IsNullOrWhiteSpace(priorityLevel))
            {
                return "Please select a priority level.";
            }
            return null;
        }
    }
}
