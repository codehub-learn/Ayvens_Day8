using Ayvens_Day8.Database;
using Microsoft.AspNetCore.Mvc;
using Ayvens_Day8.Domain;
using Ayvens_Day8.DTOs;
using Ayvens_Day8.Services;
using Microsoft.EntityFrameworkCore;

namespace Ayvens_Day8.Controllers
{

    [ApiController]
    public class CarsController : ControllerBase
    {
        private ICarService carService { get; set; }
        public CarsController(ICarService injCarService)
        {
          carService = injCarService;
        }

        [HttpGet, Route("GetCar")]
        public async Task<List<CarDto>> Get()
        {
            var cars = await carService.GetAllCars();

                //List<CarDto> carDtos = new List<CarDto>();
                //foreach (Car c in cars)
                //{
                //    carDtos.Add(new CarDto
                //    {
                //        Id = c.Id,
                //        Model = c.Model,
                //        Color = c.Color
                //    });
                //}


            return cars.Select(c => new CarDto
            {
                Id = c.Id,
                Model = c.Model,
                Color = c.Color
            }).ToList();
        }

        [HttpGet, Route("GetCarById")]
        public async Task<ActionResult<CarDto>> GetCarById(int id)
        {
            var car = await carService.GetCarById(id);
            if (car is null) return NotFound();
            return new CarDto
            {
                Id = car.Id,
                Model = car.Model,
                Color = car.Color
            };
        }

        [HttpPost, Route("AddCar")]
        public async Task<ActionResult<CarDto>> AddCar(CarDto carDto)
        {
            Car carToSave = new Car()
            {
                Model = carDto.Model,
                Color = carDto.Color,
                Mileage = 0 //Business Logic
            };

            Car savedCar = await carService.AddCar(carToSave);

            return new CarDto
            {
                Id = savedCar.Id,
                Model = savedCar.Model,
                Color = savedCar.Color
            };
        }

        [HttpDelete, Route("DeleteCar")]
        public async Task<ActionResult<bool>> DeleteCar (int id)
        {
            return await carService.DeleteCar(id);
        }

        [HttpPut, Route("ReplaceCar")]
        public async Task<ActionResult<CarDto>> ReplaceCar (CarDto dto)
        {
            Car? updatedCar = new Car()
            {
                Id = dto.Id,
                Model = dto.Model,
                Color = dto.Color,
                Mileage = 0 //Business Logic
            };

            updatedCar = await carService.ReplaceCar(updatedCar);
            if (updatedCar is null) return NotFound();

            return new CarDto
            {
                Id = updatedCar.Id,
                Model = updatedCar.Model,
                Color = updatedCar.Color
            };
        }

        [HttpPatch, Route("UpdateCar")]
        public async Task<ActionResult<CarDto>> UpdateCar(CarDto dto)
        {
            Car? updatedCar = new Car()
            {
                Id = dto.Id,
                Model = dto.Model,
                Color = dto.Color,
                Mileage = 0 //Business Logic
            };

            updatedCar = await carService.UpdateCar(updatedCar);
            if (updatedCar is null) return NotFound();

            return new CarDto
            {
                Id = updatedCar.Id,
                Model = updatedCar.Model,
                Color = updatedCar.Color
            };
        }


    }
}
