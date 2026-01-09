using ExpenseTracker.Models;
using System.Data.Entity;

namespace My_ASP.NET_Application.Models
{
    public class ExpenseDbContext : DbContext
    {
        // Constructor that tells EF which connection string to use
        public ExpenseDbContext() : base("name=DefaultConnection")
        {
        }

        // This property creates the "Expenses" table in your DB
        public DbSet<Expense> Expenses { get; set; }
    }
}