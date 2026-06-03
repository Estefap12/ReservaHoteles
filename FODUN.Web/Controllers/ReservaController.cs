using FODUN.BLL.Services;
using FODUN.Entities;
using Microsoft.AspNetCore.Mvc;

namespace FODUN.Web.Controllers
{
    public class ReservaController : Controller
    {
        private readonly IReservaService _reservaService;

        public ReservaController(IReservaService reservaService)
        {
            _reservaService = reservaService;
        }

        public async Task<IActionResult> MisReservas()
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null)
                return RedirectToAction("Login", "Usuario");

            var reservas = await _reservaService.ObtenerReservasPorUsuarioAsync(usuarioId.Value);
            return View(reservas);
        }

        [HttpGet]
        public async Task<IActionResult> CalcularTarifa(int sedeId, int? alojamientoId,
            int numHabitaciones, int numPersonas,
            DateTime fechaInicio, DateTime fechaFin, bool conLavanderia)
        {
            if (HttpContext.Session.GetInt32("UsuarioId") == null)
                return RedirectToAction("Login", "Usuario");

            var calculo = await _reservaService.CalcularTarifaTotalAsync(
                sedeId, alojamientoId, numHabitaciones,
                numPersonas, fechaInicio, fechaFin, conLavanderia);

            return Json(calculo);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(
            int SedeId,
            int NumPersonas,
            List<int> alojamientosSeleccionados,
            DateTime fechaInicio,
            DateTime fechaFin,
            int numHabitaciones,
            bool conLavanderia,
            string? Observaciones)
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null)
                return RedirectToAction("Login", "Usuario");

            try
            {
                if (alojamientosSeleccionados == null || alojamientosSeleccionados.Count == 0)
                {
                    TempData["Error"] = "Debe seleccionar al menos un alojamiento.";
                    return RedirectToAction("Index", "Sede");
                }

                var calculo = await _reservaService.CalcularTarifaTotalAsync(
                    SedeId,
                    alojamientosSeleccionados.FirstOrDefault(),
                    numHabitaciones,
                    NumPersonas,
                    fechaInicio,
                    fechaFin,
                    conLavanderia);

                var reserva = new Reserva
                {
                    UsuarioId = usuarioId.Value,
                    SedeId = SedeId,
                    NumPersonas = NumPersonas,
                    FechaLlegada = fechaInicio,
                    FechaSalida = fechaFin,
                    NumHabitaciones = numHabitaciones,
                    SolicitudLavanderia = conLavanderia,
                    FechaReserva = DateTime.Now,
                    Observaciones = Observaciones,
                    DiasOrdinarios = calculo?.DiasOrdinarios ?? 0,
                    DiasEspeciales = calculo?.DiasEspeciales ?? 0,
                    ValorHabitaciones = (calculo?.SubtotalOrdinario ?? 0) + (calculo?.SubtotalEspecial ?? 0),
                    ValorLavanderia = calculo?.ValorLavanderia ?? 0,
                    ValorTotal = calculo?.ValorTotal ?? 0
                };

                var detalles = alojamientosSeleccionados.Select(a => new DetalleReserva
                {
                    AlojamientoId = a,
                    FechaLlegada = fechaInicio,
                    FechaSalida = fechaFin,
                    ValorNoche = calculo?.ValorNocheOrdinaria ?? 0,
                    NumNoches = (int)(fechaFin - fechaInicio).TotalDays,
                    SubTotal = calculo?.ValorTotal ?? 0
                }).ToList();

                var reservaId = await _reservaService.CrearReservaAsync(reserva, detalles);
                TempData["Exito"] = "¡Reserva creada exitosamente!";
                return RedirectToAction("Detalle", new { id = reservaId });
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message + " | Inner: " + ex.InnerException?.Message;
                return RedirectToAction("Index", "Sede");
            }
        }

        public async Task<IActionResult> Detalle(int id)
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null)
                return RedirectToAction("Login", "Usuario");

            var reserva = await _reservaService.ObtenerReservaPorIdAsync(id);
            if (reserva == null) return NotFound();
            return View(reserva);
        }
    }
}