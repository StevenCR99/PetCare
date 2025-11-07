using Microsoft.AspNetCore.Mvc;
using PetCare.Data;
using PetCare.Models;

namespace PetCare.Controllers
{
    public class MascotasController : Controller
    {
        public IActionResult Index()
        {
            var mascotas = MascotasRepo.ObtenerTodos();
            return View(mascotas);
        }


        public IActionResult Create()
        {
            return View(new Mascota());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Mascota model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            MascotasRepo.Agregar(model);
            TempData["Mensaje"] = $"Mascota {model.NombreMascota} registrada correctamente";
            return RedirectToAction(nameof(Index));
        }
    } 
}
