using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vetwebsite.Models;
using VetWebsite.Data;
using VetWebsite.Models;

namespace VetWebsite.Controllers
{
    public class AdminController : Controller
    {
        private readonly VetDbContext _context;

        public AdminController(VetDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            var ownerCount = await _context.Owners.CountAsync();
            var petCount = await _context.Pets.CountAsync();

            var income = await _context.Transactions
                .Where(t => t.Type == TransactionType.Income)
                .SumAsync(t => (decimal?)t.Amount) ?? 0;

            var expense = await _context.Transactions
                .Where(t => t.Type == TransactionType.Expense)
                .SumAsync(t => (decimal?)t.Amount) ?? 0;

            var viewModel = new AdminDashboardViewModel
            {
                OwnerCount = ownerCount,
                PetCount = petCount,
                TotalIncome = income,
                TotalExpense = expense
            };

            return View(viewModel);
        }
    }
}

