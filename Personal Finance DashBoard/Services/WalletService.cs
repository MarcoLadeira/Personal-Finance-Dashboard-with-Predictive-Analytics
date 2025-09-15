using Personal_Finance_DashBoard.Repository;
using Personal_Finance_DashBoard.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Personal_Finance_DashBoard.Services
{
    public class WalletService
    {
        private readonly ApplicationDbContext _context;

        public WalletService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Add new wallet
        public async Task AddWalletAsync(Wallet wallet)
        {
            _context.Wallets.Add(wallet);
            await _context.SaveChangesAsync();
        }

        // Get wallet by ID
        public async Task<Wallet> GetWalletByIdAsync(int walletId)
        {
            return await _context.Wallets
                .Include(w => w.User)
                .FirstOrDefaultAsync(w => w.Id == walletId);
        }

        // Get wallets by user ID
        public async Task<List<Wallet>> GetWalletsByUserIdAsync(int userId)
        {
            return await _context.Wallets
                .Where(w => w.User.UserID == userId)
                .ToListAsync();
        }

        // Update wallet
        public async Task UpdateWalletAsync(Wallet wallet)
        {
            _context.Wallets.Update(wallet);
            await _context.SaveChangesAsync();
        }

        // Delete wallet
        public async Task DeleteWalletAsync(Wallet wallet)
        {
            _context.Wallets.Remove(wallet);
            await _context.SaveChangesAsync();
        }
    }
}