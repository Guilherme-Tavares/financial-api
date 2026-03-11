namespace FinancialApi.Models
{
    public class Expense
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public required string Description { get; set; }
        public required string Category { get; set; }
        public required decimal Cost { get; set; }
        public required DateOnly DueDate { get; set; }
        public string? Status { get; set; }
        public DateTime? PaymentDate { get; set; }
    }
}
