using System.ComponentModel.DataAnnotations;

namespace Vetwebsite.Models
{
    public class Owner
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string? Name { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }

        [Phone]
        public string? Phone { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public ICollection<Pet> Pets { get; set; } = new List<Pet>();
    }
}
