namespace FinancialApi.Models
{
    public class Income
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public required string Description { get; set; }
        public required string Category { get; set; }
        public required decimal Amount { get; set; }
        public required DateOnly EstimatedDate { get; set; }
        public string? Note { get; set; }
        public string? Status { get; set; }
        public DateTime? ReceivedDate { get; set; }
    }
}
