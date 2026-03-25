using Educobrosv4.Models;
using Microsoft.AspNetCore.Mvc;

namespace EduCobros.Controllers
{
    public class PagosController : Controller
    {
        // Lista de pagos
        private static List<Pago> _pagos = new List<Pago>();

        // Lista de estudiantes (simulada)
        private static List<Estudiante> _estudiantes = new List<Estudiante>
        {
            new Estudiante { Id = 1, Nombre = "María García" },
            new Estudiante { Id = 2, Nombre = "Carlos Rodríguez" },
            new Estudiante { Id = 3, Nombre = "Ana Martínez" }
        };

        // GET: /Pagos
        public IActionResult Index()
        {
            return View(_pagos);
        }

        // GET: /Pagos/Create
        public IActionResult Create()
        {
            ViewBag.Estudiantes = _estudiantes;
            return View();
        }

        // POST: /Pagos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Pago pago)
        {
            if (ModelState.IsValid)
            {
                pago.Id = _pagos.Count + 1;
                _pagos.Add(pago);
                return RedirectToAction("Index");
            }

            ViewBag.Estudiantes = _estudiantes;
            return View(pago);
        }

        // GET: /Pagos/Delete/5
        public IActionResult Delete(int id)
        {
            var pago = _pagos.FirstOrDefault(p => p.Id == id);
            if (pago != null)
            {
                _pagos.Remove(pago);
            }

            return RedirectToAction("Index");
        }
    }
}