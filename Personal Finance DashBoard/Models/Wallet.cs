namespace Personal_Finance_DashBoard.Models
{
    public class Wallet
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public User User { get; set; }

        public WalletType Type { get; set; }
        public decimal Balance {  get; set; }
        public string Currency { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }



        public Wallet(int id, string name, string description, User user, WalletType type, decimal balance, string currency, DateTime createdDate, DateTime updatedDate)
        {
            Id = id;
            Name = name;
            Description = description;
            User = user;
            Type = type;
            Balance = balance;
            Currency = currency;
            CreatedDate = createdDate;
            UpdatedDate = updatedDate;
        }

        public Wallet()
        {
        }




    }
}
