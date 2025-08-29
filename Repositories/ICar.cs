using CarRentalManagementSystem.Models;

namespace CarRentalManagementSystem.Repositories
{
    public interface ICar
    {
        Task AddCar(Car car);
        Task<Car> GetCarById(int carId);

        Task<IEnumerable<Car>> GetAllCars();

        Task UpdateCar(int carId, Car car);

        Task DeleteCar(int carId);
    }
}
