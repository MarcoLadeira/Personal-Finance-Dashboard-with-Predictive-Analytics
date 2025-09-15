namespace Personal_Finance_DashBoard.ViewModels
{
    public class DashboardViewModel : BaseViewModel
    {
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal NetWorth { get; set; }
        public decimal NetBalance => TotalIncome - TotalExpenses;
        public List<TransactionViewModel> RecentTransactions { get; set; } = new();
        public Dictionary<string, decimal> ExpensesByCategory { get; set; } = new();
        public Dictionary<string, decimal> IncomeBySource { get; set; } = new();
    }
}
