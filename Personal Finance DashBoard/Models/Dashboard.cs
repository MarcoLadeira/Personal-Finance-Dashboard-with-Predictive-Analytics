namespace Personal_Finance_DashBoard.Models
{
    public class Dashboard
    {
        public ICollection<Wallet> Wallets { get; set; }
        public ICollection<Transaction> Transactions { get; set; }
        public ICollection<Notifications> UserNotifications { get; set; }
        public User User { get; set; }

        public Dashboard(ICollection<Wallet> wallets, ICollection<Transaction> transactions, ICollection<Notifications> userNotifications, User user)
        {
            Wallets = wallets;
            Transactions = transactions;
            UserNotifications = userNotifications;
            User = user;
        }

        public Dashboard()
        {
            Wallets = new List<Wallet>();
            Transactions = new List<Transaction>();
            UserNotifications = new List<Notifications>();
        }


    }
}
