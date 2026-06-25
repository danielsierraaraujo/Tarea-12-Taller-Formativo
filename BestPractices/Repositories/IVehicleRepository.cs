using Best_Practices.Models;

namespace Best_Practices.Repositories
{
    public interface IVehicleRepository
    {
        void AddVehicle(Vehicle vehicle);
        Vehicle Find(string id);
    }
}