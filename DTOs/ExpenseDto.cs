using System.ComponentModel.DataAnnotations;

namespace FinancialApi.DTOs
{
    public class ExpenseDto
    {
        // Description
        [Required(ErrorMessage = "The Description field is required.")]
        [MinLength(5, ErrorMessage = "Minimum length: 5 characters.")]
        public required string Description { get; set; }
        // Category
        [Required(ErrorMessage = "The Category field is required.")]
        public required string Category { get; set; }
        // Cost
        [Required(ErrorMessage = "The Cost field is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "The value must be greater than zero.")]
        public required decimal Cost { get; set; }
        // DueDate
        [Required(ErrorMessage = "The DueDate field is required.")]
        public required DateOnly DueDate { get; set; }
    }
}
