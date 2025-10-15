using Ayvens_Day8.Database;
using Ayvens_Day8.Domain;
using Microsoft.EntityFrameworkCore;

namespace Ayvens_Day8.Services
{
    public class CarService: ICarService
    {
        private ApiContext context { get; set; }
        public CarService (ApiContext injectedContext)
        {
            context = injectedContext;
        }

        public async Task<List<Car>> GetAllCars()
        {
            return await context.Cars.ToListAsync();
        }

        public async Task<Car?> GetCarById(int id)
        {
            return await context.Cars.SingleOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Car> AddCar (Car car)
        {
            context.Add(car);
            await context.SaveChangesAsync();
            return car;
        }

        public async Task<bool> DeleteCar (int id)
        {
            Car? carToDelete = await context.Cars.SingleOrDefaultAsync(c => c.Id == id);
            if (carToDelete is null) return false;

            context.Remove(carToDelete);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<Car?> ReplaceCar (Car car)
        {
            var CarToUpdate = await context.Cars.SingleOrDefaultAsync(c => c.Id == car.Id);
            if (CarToUpdate is null) return null;

            CarToUpdate.Model = car.Model;
            CarToUpdate.Color = car.Color;
            CarToUpdate.Mileage = 0; //Business Logic
            await context.SaveChangesAsync();

            return CarToUpdate;
        }

        public async Task<Car?> UpdateCar (Car car)
        {
            var CarToUpdate = await context.Cars.SingleOrDefaultAsync(c => c.Id == car.Id);
            if (CarToUpdate is null) return null;

            if (car.Color != null) CarToUpdate.Color = car.Color;
            if (car.Model != null) CarToUpdate.Model = car.Model;

            await context.SaveChangesAsync();
            return CarToUpdate;
        }
    }
}
