using Personal_Finance_DashBoard.Repository;
using Personal_Finance_DashBoard.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
namespace Personal_Finance_DashBoard.Services;
    public class NotificationService
    {
        private readonly ApplicationDbContext _context;

    public NotificationService(ApplicationDbContext context)
    {
        _context = context;
    }

    //add new notification 
    public async Task AddNotificationAsync(Notifications notifications)
    {
        _context.Notifications.Add(notifications);
        await _context.SaveChangesAsync();
    }
    //Get notifications by userID
    public async Task<List<Notifications>> GetNotificationsByUserIdAsync(int userId)
    {
        return await _context.Notifications
            .Where(n => n.UserId == userId)
            .ToListAsync();
    }
    //Update an existing notification
    public async Task UpdateNotificationAsync(Notifications notifications)
    {
        _context.Notifications.Update(notifications);
        await _context.SaveChangesAsync();
    }
    //delete a notification
    public async Task DeleteNotificationsAsync(Notifications notifications)
    {
        _context.Notifications.Remove(notifications);
        await _context.SaveChangesAsync();
    }


    }
