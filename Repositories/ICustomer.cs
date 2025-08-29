using CarRentalManagementSystem.Models;

namespace CarRentalManagementSystem.Repositories
{
    public interface ICustomer
    {
        Task AddCustomer(Customer customer);
        Task<Customer> GetCustomerById(int customerId);
        Task<IEnumerable<Customer>> GetAllCustomers();
        Task UpdateCustomer(int customerId, Customer customer);
        Task DeleteCustomer(int customerId);
    }
}
