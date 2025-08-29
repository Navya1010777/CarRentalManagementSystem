using CarRentalManagementSystem.Models;

namespace CarRentalManagementSystem.Repositories
{
    public interface IRental
    {
        Task AddRental(Rental rental);
        Task<Rental> GetRentalById(int rentalId);
        Task<IEnumerable<Rental>> GetAllRentals();
        Task UpdateRental(int rentalId, Rental rental);
        Task DeleteRental(int rentalId);
    }
}
