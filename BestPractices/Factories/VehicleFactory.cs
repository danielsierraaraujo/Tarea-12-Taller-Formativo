using Best_Practices.Models;
using Best_Practices.ModelBuilders;

namespace Best_Practices.Factories
{
    // Creador Abstracto
    public abstract class VehicleFactory
    {
        // Instanciamos el builder que ya tienes
        protected CarBuilder _builder = new CarBuilder();
        
        public abstract Car CreateVehicle();
    }

    // Fábrica para el nuevo requerimiento: Ford Escape
    public class EscapeFactory : VehicleFactory
    {
        public override Car CreateVehicle()
        {
            return _builder.SetBrand("Ford")
                           .SetModel("Escape")
                           .SetColor("Red")
                           .Build();
        }
    }

    // Fábrica para Mustang
    public class MustangFactory : VehicleFactory
    {
        public override Car CreateVehicle()
        {
            return _builder.SetBrand("Ford")
                           .SetModel("Mustang")
                           .SetColor("Black")
                           .Build();
        }
    }

    // Fábrica para Explorer
    public class ExplorerFactory : VehicleFactory
    {
        public override Car CreateVehicle()
        {
            return _builder.SetBrand("Ford")
                           .SetModel("Explorer")
                           .SetColor("White")
                           .Build();
        }
    }
}