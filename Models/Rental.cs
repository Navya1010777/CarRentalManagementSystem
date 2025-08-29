using System.ComponentModel.DataAnnotations;

namespace CarRentalManagementSystem.Models
{
    public class Rental
    {
        [Key]
        public int Id { get; set; }
        public int CarId { get; set; }
        public int CustomerId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal TotalCost { get; set; }

        public RentalStatus status { get; set; }
        // Navigation properties
        public Car Car { get; set; }
        public Customer Customer { get; set; }

        public Payment Payment { get; set; }
    }
}
