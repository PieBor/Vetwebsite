using System.ComponentModel.DataAnnotations;

namespace Vetwebsite.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        public int AppointmentId { get; set; }
        public Appointment? Appointment { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public TransactionType Type { get; set; }

        [Required, DataType(DataType.DateTime)]
        public DateTime Date { get; set; }

        [StringLength(200)]
        public string? Description { get; set; }
    }

    public enum TransactionType
    {
        Income,
        Expense
    }
}
