using System.ComponentModel.DataAnnotations;

namespace CarRentalManagementSystem.Models
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }
        public int RentalId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public PaymentMethod Method { get; set; }
        public string TransactionId { get; set; }
        // Navigation property
        public Rental Rental { get; set; }
    }
}
