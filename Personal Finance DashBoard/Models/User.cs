using System.Collections;
using System.Runtime.CompilerServices;

namespace Personal_Finance_DashBoard.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string ProfilePictureURL {  get; set; }


        public ICollection<Wallet> Wallets { get; set; }
        public ICollection<Transaction> Transactions { get; set; }
        public ICollection<Notifications> Notifications { get; set; }



        public User() 
        {
            Wallets = new List<Wallet>();
            Transactions = new List<Transaction>();
            Notifications = new List<Notifications>();
        }
        
        //Paremeterised Constructors
        public User(string name, string email, string profilePictureURL) 
        {
            Name = name;
            Email = email;
            ProfilePictureURL = profilePictureURL;

            //Initialise Constructors
            Wallets = new List<Wallet>();
            Transactions = new List<Transaction>();
            Notifications= new List<Notifications>();
        }



    }
}
