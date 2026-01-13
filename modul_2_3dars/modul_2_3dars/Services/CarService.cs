using modul_2_3dars.Models;

namespace modul_2_3dars.Services;

public class CarService
{
    List<Car> Cars = new List<Car>();


    public Guid AddCar(Car car)
    {
        car.CarId = Guid.NewGuid();
        Cars.Add(car);
        return car.CarId;
    }

    public Car? GetCarById(Guid carId)
    {
        foreach (var car in Cars)
        {
            if (car.CarId == carId)
            {
                return car;
            }
        }
        return null;
    }

    public bool DeleteCar(Guid carId)
    {
        foreach( var car in Cars)
        {
            if (car.CarId == carId)
            {
                Cars.Remove(car);
                return true;
            }
        }
        return false;
    }


    public List<Car> GetAllCars()
    {
        return Cars;
    }

    //public bool UpdateCar(Guid carId, Car car)
    //{

    //    for ( var i = 0; i < Cars.Count; i++)
    //    {
    //        if (Cars[i].CarId == carId)
    //        {
    //            Cars[i].Model = car.Model;
    //            Cars[i].Color = car.Color;
    //            Cars[i].Brand = car.Brand;
    //            Cars[i].Price = car.Price;
    //            return true;

    //        }
    //    }
    //    return false;
    //}

    public bool UpdateCar(Guid carId, Car newcar)
    {
        var car = GetCarById(carId);

        if (car == null) 
        {
            return false;
        }

        car.Price = newcar.Price;
        car.Brand = newcar.Brand;
        car.Model = newcar.Model; 
        car.Color = newcar.Color;

        return true;

    }









}
