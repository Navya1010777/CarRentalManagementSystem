using CarRentalManagementSystem.Data;
using CarRentalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CarRentalManagementSystem.Repositories
{
    public class CarRepo : ICar
    {
        private readonly ApplicationDbContext _context;

        public CarRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddCar(Car car)
        {
            await _context.AddAsync(car);
            await _context.SaveChangesAsync();
        }

        public async Task<Car?> GetCarById(int id)
        {
            var car = await _context.Cars.FindAsync(id);
            return car;
        }

        public async Task<IEnumerable<Car>> GetAllCars()
        {
            var cars = await _context.Cars.ToListAsync();
            return cars;
        }

        public async Task UpdateCar(int carId, Car car)
        {
            var existingCar = await _context.Cars.FindAsync(carId);
            if (existingCar != null)
            {
                existingCar.Make = car.Make;
                existingCar.Model = car.Model;
                existingCar.Year = car.Year;
                existingCar.LicensePlate = car.LicensePlate;
                existingCar.IsAvailable = car.IsAvailable;
                existingCar.RentalPricePerDay = car.RentalPricePerDay;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteCar(int carId)
        {
            var car = await _context.Cars.FindAsync(carId);
            if (car != null)
            {
                _context.Cars.Remove(car);
                await _context.SaveChangesAsync();
            }
        }
    }
}
