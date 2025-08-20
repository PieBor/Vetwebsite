namespace VetWebsite.Models
{
    public class AdminDashboardViewModel
    {
        public int OwnerCount { get; set; }
        public int PetCount { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal TotalExpense { get; set; }

        public decimal Profit => TotalIncome - TotalExpense;
    }
}
