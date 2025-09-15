namespace Personal_Finance_DashBoard.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public int Status { get; set; }


        //relationships
        public int WalletId {  get; set; }
        public Wallet Wallet { get; set; }
        public User User { get; set; }
        public int UserId { get; set; }



        public Transaction() { }

        public Transaction(int id, string name, string description, DateTime createdDate, DateTime updatedDate, int status, int walletId, Wallet wallet, User user, int userId)
        {
            Id = id;
            Name = name;
            Description = description;
            CreatedDate = createdDate;
            UpdatedDate = updatedDate;
            Status = status;
            WalletId = walletId;
            Wallet = wallet;
            User = user;
            UserId = userId;
        }
    }
}
