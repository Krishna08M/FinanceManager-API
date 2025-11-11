namespace FinanceManager.Api.Models
{
    public class Budget
    {
        public int Id { get; set; }
        public required string Category { get; set; } 
        public decimal Limit { get; set; } 
        public int Month { get; set; } 
        public int Year { get; set; }
    }
}