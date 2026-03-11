using System.ComponentModel.DataAnnotations;

namespace FinancialApi.DTOs
{
    public class UpdateExpenseDto : ExpenseDto
    {
        [Required]
        public required string Status { get; set; }
        public DateTime? PaymentDate { get; set; }
    }
}
