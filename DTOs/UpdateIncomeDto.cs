using System.ComponentModel.DataAnnotations;

namespace FinancialApi.DTOs
{
    public class UpdateIncomeDto : IncomeDto
    {
        [Required]
        public required string Status { get; set; }
        public DateTime? ReceivedDate { get; set; }
    }
}
