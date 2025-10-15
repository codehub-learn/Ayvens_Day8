using Ayvens_Day8.Domain;

namespace Ayvens_Day8.Services
{
    public interface ICarService
    {
        public Task<List<Car>> GetAllCars();
        public Task<Car?> GetCarById(int id);
        public Task<Car> AddCar(Car car);
        public Task<bool> DeleteCar(int id);
        public Task<Car?> ReplaceCar(Car car);
        public Task<Car?> UpdateCar(Car car);
    }
}
