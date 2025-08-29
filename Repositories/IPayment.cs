using CarRentalManagementSystem.Models;

namespace CarRentalManagementSystem.Repositories
{
    public interface IPayment
    {
        Task AddPayment(Payment payment);
        Task<Payment> GetPaymentById(int id);

        Task<IEnumerable<Payment>> GetAllPayments();

        Task UpdatePayment(int id,  Payment payment);

        Task DeletePayment(int id);


    }
}
