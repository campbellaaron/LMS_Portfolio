using System.ComponentModel.DataAnnotations;

namespace LMS.Shared.DTOs
{
    public class CourseFormModel
    {
        [Required(ErrorMessage = "Every course needs a title!")]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Range(0, 1000, ErrorMessage = "Price must be between 0 and 1000")]
        public decimal Price { get; set; }

        public string? ThumbnailUrl { get; set; }
    }
}