using Microsoft.EntityFrameworkCore;
using Personal_Finance_DashBoard.Models;
namespace Personal_Finance_DashBoard.Repository
{
    public class ApplicationDbContext : DbContext
    {
        //Allows this constructor to be properly configured and used by Entity Framework Core
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }


        //Database Sets Tables
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<Notifications> Notifications { get; set; }

        //build model using ModelBuilder
        protected override void OnModelCreating(ModelBuilder modelbuilder)
        {
            base.OnModelCreating(modelbuilder);
            
            modelbuilder.Entity<Wallet>()
                .Property(w => w.Balance)
                .HasPrecision(18, 2);
        }
    }
}
