namespace Personal_Finance_DashBoard.ViewModels
{
    public class TransactionViewModel : BaseViewModel
    {
        public string TransactionId { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Category { get; set; }
        public string AccountId { get; set; }
        public string UserId { get; set; } // Foreign key to User
    }
}
