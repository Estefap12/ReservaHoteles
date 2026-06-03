using FODUN.BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace FODUN.Web.Controllers
{
    public class SedeController : Controller
    {
        private readonly IReservaService _reservaService;

        public SedeController(IReservaService reservaService)
        {
            _reservaService = reservaService;
        }

        // GET: Listado de sedes
        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetInt32("UsuarioId") == null)
                return RedirectToAction("Login", "Usuario");

            var sedes = await _reservaService.ObtenerSedesAsync();
            return View(sedes);
        }

        // GET: Detalle de sede
        public async Task<IActionResult> Detalle(int id)
        {
            if (HttpContext.Session.GetInt32("UsuarioId") == null)
                return RedirectToAction("Login", "Usuario");

            var sede = await _reservaService.ObtenerSedePorIdAsync(id);
            if (sede == null) return NotFound();
            return View(sede);
        }

        // GET: Disponibilidad
        public async Task<IActionResult> Disponibilidad(int sedeId, DateTime fechaInicio, DateTime fechaFin, int numPersonas)
        {
            if (HttpContext.Session.GetInt32("UsuarioId") == null)
                return RedirectToAction("Login", "Usuario");

            var disponibilidad = await _reservaService.ObtenerDisponibilidadPorPersonasAsync(sedeId, fechaInicio, fechaFin, numPersonas);
            ViewBag.SedeId = sedeId;
            ViewBag.FechaInicio = fechaInicio;
            ViewBag.FechaFin = fechaFin;
            ViewBag.NumPersonas = numPersonas;
            return View(disponibilidad);
        }
    }
}