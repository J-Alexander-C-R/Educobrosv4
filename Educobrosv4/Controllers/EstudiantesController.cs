using Microsoft.AspNetCore.Mvc;
using Educobrosv4.Models;
namespace EduCobros.Controllers
{
    public class EstudiantesController : Controller
    {
        // Lista en memoria (reemplazaremos con BD en Sesión 5)
        private static List<Estudiante> _estudiantes = new List<Estudiante>
        {
            new Estudiante { Id = 1, Nombre = "María García Pérez", Grado = "4to Primaria", Mensualidad = 4500, MesesDebidos = 0 },
            new Estudiante { Id = 2, Nombre = "Carlos Rodríguez", Grado = "6to Primaria", Mensualidad = 4500, MesesDebidos = 2 },
            new Estudiante { Id = 3, Nombre = "Ana Martínez Díaz", Grado = "2do Sec.", Mensualidad = 5200, MesesDebidos = 0 },
            new Estudiante { Id = 4, Nombre = "Luis Hernández", Grado = "3ro Sec.", Mensualidad = 5200, MesesDebidos = 4 },
            new Estudiante { Id = 5, Nombre = "Sofía Reyes Guzmán", Grado = "1ro Primaria", Mensualidad = 3800, MesesDebidos = 0 }
        };

        // GET: /Estudiantes
        public IActionResult Index()
        {
            return View(_estudiantes);
        }

        // GET: /Estudiantes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Estudiantes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Estudiante estudiante)
        {
            if (ModelState.IsValid)
            {
                estudiante.Id = _estudiantes.Max(e => e.Id) + 1;
                _estudiantes.Add(estudiante);
                return RedirectToAction("Index");
            }
            return View(estudiante);
        }

        // GET: /Estudiantes/Delete/5
        public IActionResult Delete(int id)
        {
            var est = _estudiantes.FirstOrDefault(e => e.Id == id);
            if (est == null) return NotFound();
            _estudiantes.Remove(est);
            return RedirectToAction("Index");
        }
    }
}