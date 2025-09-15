using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Personal_Finance_DashBoard.Models;
using Personal_Finance_DashBoard.Services;
using Personal_Finance_DashBoard.ViewModels;

namespace Personal_Finance_DashBoard.Controllers
{
    public class HomeController : Controller
    {
        private readonly TransactionService _transactionService;

        public HomeController(TransactionService transactionService)
        {
            _transactionService = transactionService;
        } 

        public async Task<IActionResult> Index()
        {
            var transactions = await _transactionService.GetTransactionsByUserIdAsync(1);

            var viewModel = new DashboardViewModel
            {
                TotalIncome = transactions
                .Where(t => t.Amount > 0)
                .Sum(t => t.Amount),

                TotalExpenses = transactions
                .Where(t => t.Amount < 0)
                .Sum(t => Math.Abs(t.Amount)),

                NetWorth = transactions.Sum(t => t.Amount),

                RecentTransactions = transactions
                .OrderByDescending(t => t.CreatedDate)
                .Take(5)
                .Select(t => new TransactionViewModel
                {
                    TransactionId = t.Id.ToString(),
                    Description = t.Description,
                    Amount = t.Amount,
                    Category = t.Category,
                    Date = t.CreatedDate,
                    AccountId = t.WalletId.ToString(),
                    UserId = t.UserId.ToString()
                }).ToList(),

                ExpensesByCategory = transactions
                .Where(t => t.Amount < 0)
                .GroupBy(t => t.Category)
                .ToDictionary(g => g.Key, g => g.Sum(t => Math.Abs(t.Amount))),

                IncomeBySource = transactions
                .Where(t => t.Amount > 0)
                .GroupBy(t => t.Category)
                .ToDictionary(g => g.Key, g => g.Sum(t => t.Amount))
            };
           return View(viewModel);
        }

    }
}