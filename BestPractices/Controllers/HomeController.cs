using Best_Practices.Infraestructure.Singletons;
using Best_Practices.Models;
using Best_Practices.Repositories;
using Best_Practices.Factories; // <-- NUESTRO NUEVO NAMESPACE DEL FACTORY
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;

namespace Best_Practices.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IVehicleRepository _vehicleRepository;

        public HomeController(IVehicleRepository vehicleRepository, ILogger<HomeController> logger)
        {
            _vehicleRepository = vehicleRepository;
            _logger = logger;
        }

        public IActionResult Index()
        {
            var model = new HomeViewModel();
            model.Vehicles = VehicleCollection.Instance.Vehicles; // Mantenemos la lógica original para que la vista funcione
            string error = Request.Query.ContainsKey("error") ? Request.Query["error"].ToString() : null;
            ViewBag.ErrorMessage = error;

            return View(model);
        }

        [HttpGet]
        public IActionResult AddMustang()
        {
            // CAMBIO: Usamos nuestra nueva fábrica que inyecta el año y las 20 propiedades
            var factory = new MustangFactory();
            var vehicle = factory.CreateVehicle();
            _vehicleRepository.AddVehicle(vehicle);
            return Redirect("/");
        }

        [HttpGet]
        public IActionResult AddExplorer()
        {
            // CAMBIO: Usamos nuestra nueva fábrica
            var factory = new ExplorerFactory();
            var vehicle = factory.CreateVehicle();
            _vehicleRepository.AddVehicle(vehicle);
            return Redirect("/");
        }

        // NUEVO REQUERIMIENTO: Agregar el modelo Escape solicitado por el negocio
        [HttpGet]
        public IActionResult AddEscape()
        {
            var factory = new EscapeFactory();
            var vehicle = factory.CreateVehicle();
            _vehicleRepository.AddVehicle(vehicle);
            return Redirect("/");
        }

        // --- LOS MÉTODOS DE ABAJO SE QUEDAN EXACTAMENTE IGUAL ---

        [HttpGet]
        public IActionResult StartEngine(string id)
        {
            try
            {
                var vehicle = _vehicleRepository.Find(id);
                vehicle.StartEngine();
                return Redirect("/");
            }
            catch(Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return Redirect($"/?error={ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult AddGas(string id)
        {
            try
            {
                var vehicle = _vehicleRepository.Find(id);
                vehicle.AddGas();
                return Redirect("/");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return Redirect($"/?error={ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult StopEngine(string id)
        {
            try
            {
                var vehicle = _vehicleRepository.Find(id);
                vehicle.StopEngine();
                return Redirect("/");
            }
            catch(Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return Redirect($"/?error={ex.Message}");
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}