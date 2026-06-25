using Best_Practices.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Best_Practices.ModelBuilders
{
    public class CarBuilder
    {
        public string Brand = "Ford";
        public string Model = "Mustang";
        public string Color = "Red";

        public CarBuilder SetBrand(string brand)
        {
            Brand = brand;
            return this;
        }

        public CarBuilder SetModel(string model)
        {
            Model = model;
            return this;
        }

        public CarBuilder SetColor(string color)
        {
            Color = color;
            return this;
        }
        
        public Car Build()
        {
            // 1. Instanciamos el auto con los datos básicos que tenías
            var car = new Car(Color, Brand, Model);
            
            // 2. REQUERIMIENTO: Asignamos el año actual
            car.Year = DateTime.Now.Year;
            
            // 3. REQUERIMIENTO: Preparamos el diccionario para las 20 propiedades del siguiente sprint
            car.DefaultProperties.Add("SecurityPackage", "Standard");
            car.DefaultProperties.Add("Transmission", "Automatic");
            // Nota: Aquí se agregarán las demás en el futuro sin modificar la clase Vehicle
            
            return car;
        }
    }
}