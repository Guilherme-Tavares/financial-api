using System.ComponentModel.DataAnnotations;

namespace FinancialApi.DTOs
{
    public class IncomeDto
    {
        // Description
        [Required(ErrorMessage = "The Description field is required.")]
        [MinLength(5, ErrorMessage = "Minimum length: 5 characters.")]
        public required string Description { get; set; }
        // Category
        [Required(ErrorMessage = "The Category field is required.")]
        public required string Category { get; set; }
        // Amount
        [Required(ErrorMessage = "The Amount field is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "The value must be greater than zero.")]
        public required decimal Amount { get; set; }
        // EstimatedDate
        [Required(ErrorMessage = "The EstimatedDate field is required.")]
        public required DateOnly EstimatedDate { get; set; }
        // Note
        public string? Note {  get; set; }
    }
}
