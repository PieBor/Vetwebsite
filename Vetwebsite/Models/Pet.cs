using System.ComponentModel.DataAnnotations;

namespace Vetwebsite.Models
{
    public class Pet
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string? Name { get; set; }

        [StringLength(50)]
        public string? Species { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        public int OwnerId { get; set; }
        public Owner? Owner { get; set; }

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
