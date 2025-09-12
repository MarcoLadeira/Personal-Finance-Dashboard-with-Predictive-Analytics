namespace Personal_Finance_DashBoard.Models
{
    public class Notifications
    {
        public int Id { get; set; }
        public bool isRead {  get; set; }
        public User User { get; set; }
        public int UserId { get; set; }
        public string message { get; set; }

        public Notifications(int id, bool isRead, User user, string message)
        {
            Id = id;
            this.isRead = isRead;
            User = user;
            this.message = message;
        }

        public Notifications()
        {
        }


    }
}
