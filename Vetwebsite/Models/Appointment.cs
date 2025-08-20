using System.ComponentModel.DataAnnotations;
using System.Transactions;

namespace Vetwebsite.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        public int PetId { get; set; }
        public Pet? Pet { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime Date { get; set; }

        [Required, StringLength(100)]
        public string? Service { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        [Required]
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;

        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }

    public enum AppointmentStatus
    {
        Pending,
        Confirmed,
        Completed,
        Cancelled
    }
}
