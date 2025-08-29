using System.ComponentModel.DataAnnotations;

namespace CarRentalManagementSystem.Models
{
    public class Car
    {
        [Key]
        public int Id { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }

        [Required]
        public string LicensePlate { get; set; }

        [Required]
        public bool IsAvailable { get; set; }

        [Required]
        public decimal RentalPricePerDay { get; set; }

        public ICollection<Rental> Rentals { get; set; } = new List<Rental>();

    }
}
