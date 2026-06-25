using System.Linq;
using Best_Practices.Models;
using Best_Practices.Infraestructure.Singletons;

namespace Best_Practices.Repositories
{
    public class MyVehiclesRepository : IVehicleRepository
    {
        public void AddVehicle(Vehicle vehicle)
        {
            // Usamos la colección original en memoria para que se muestre en el Index
            VehicleCollection.Instance.Vehicles.Add(vehicle);
        }

        public Vehicle Find(string id)
        {
            // Buscamos el auto por su ID para poder echarle gasolina o encenderlo
            return VehicleCollection.Instance.Vehicles.FirstOrDefault(v => v.ID.ToString() == id);
        }
    }
}