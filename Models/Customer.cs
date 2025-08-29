using System.ComponentModel.DataAnnotations;

namespace CarRentalManagementSystem.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [Phone]
        public string PhoneNumber { get; set; }

        [Required]
        public string DriverLicenseNumber { get; set; }

        public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
    }
}
