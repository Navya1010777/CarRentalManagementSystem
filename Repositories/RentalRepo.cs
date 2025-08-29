using CarRentalManagementSystem.Data;
using CarRentalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CarRentalManagementSystem.Repositories
{
    public class RentalRepo : IRental
    {
        private readonly ApplicationDbContext _context;
        public RentalRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddRental(Rental rental)
        {
            await _context.Rentals.AddAsync(rental);
            await _context.SaveChangesAsync();
        }

        public async Task<Rental> GetRentalById(int id)
        {
            return await _context.Rentals.FindAsync(id);
        }

        public async Task<IEnumerable<Rental>> GetAllRentals()
        {
            return await _context.Rentals.ToListAsync();
        }

        public async Task UpdateRental(int id, Rental rental)
        {
            var existingRental = await _context.Rentals.FindAsync(id);
            if (existingRental != null)
            {
                existingRental.CarId = rental.CarId;
                existingRental.CustomerId = rental.CustomerId;
                existingRental.StartDate = rental.StartDate;
                existingRental.EndDate = rental.EndDate;
                existingRental.TotalCost = rental.TotalCost;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteRental(int id)
        {
            var rental = await _context.Rentals.FindAsync(id);
            if (rental != null)
            {
                _context.Rentals.Remove(rental);
                await _context.SaveChangesAsync();
            }
        }
    }
}
