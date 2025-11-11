namespace FinanceManager.Api.Models
{
    public class BudgetReportItem
    {
        public required string Category { get; set; }
        public required decimal Spent { get; set; }
        public required decimal Limit { get; set; }
        public required decimal Remaining { get; set; }
    }
}