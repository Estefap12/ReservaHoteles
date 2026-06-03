using FODUN.BLL.Services;
using FODUN.DAL.Repositories;
using FODUN.Entities;
using FODUN.Entities.DTOs;

namespace FODUN.BLL.Services
{
    public class ReservaService : IReservaService
    {
        private readonly IReservaRepository _repository;

        public ReservaService(IReservaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Sede>> ObtenerSedesAsync()
        {
            return await _repository.ObtenerSedesAsync();
        }

        public async Task<Sede> ObtenerSedePorIdAsync(int sedeId)
        {
            if (sedeId <= 0)
                throw new ArgumentException("El ID de sede no es válido.");
            return await _repository.ObtenerSedePorIdAsync(sedeId);
        }

        public async Task<List<DisponibilidadDTO>> ObtenerDisponibilidadAsync(
            int sedeId, DateTime fechaInicio, DateTime fechaFin)
        {
            if (fechaInicio >= fechaFin)
                throw new ArgumentException("La fecha de llegada debe ser menor a la fecha de salida.");
            if (fechaInicio < DateTime.Today)
                throw new ArgumentException("La fecha de llegada no puede ser en el pasado.");

            return await _repository.ObtenerDisponibilidadAsync(sedeId, fechaInicio, fechaFin);
        }

        public async Task<List<DisponibilidadDTO>> ObtenerDisponibilidadPorPersonasAsync(
            int sedeId, DateTime fechaInicio, DateTime fechaFin, int numPersonas)
        {
            if (fechaInicio >= fechaFin)
                throw new ArgumentException("La fecha de llegada debe ser menor a la fecha de salida.");
            if (numPersonas <= 0)
                throw new ArgumentException("El número de personas debe ser mayor a cero.");

            return await _repository.ObtenerDisponibilidadPorPersonasAsync(sedeId, fechaInicio, fechaFin, numPersonas);
        }

        public async Task<List<TarifaDTO>> ConsultarTarifasAsync(
            int sedeId, DateTime fechaInicio, DateTime fechaFin, int numPersonas, int? alojamientoId)
        {
            if (fechaInicio >= fechaFin)
                throw new ArgumentException("Las fechas no son válidas.");
            if (numPersonas <= 0)
                throw new ArgumentException("El número de personas debe ser mayor a cero.");

            return await _repository.ConsultarTarifasAsync(sedeId, fechaInicio, fechaFin, numPersonas, alojamientoId);
        }

        public async Task<CalculoTarifaDTO> CalcularTarifaTotalAsync(
            int sedeId, int? alojamientoId, int numHabitaciones, int numPersonas,
            DateTime fechaInicio, DateTime fechaFin, bool conLavanderia)
        {
            if (fechaInicio >= fechaFin)
                throw new ArgumentException("Las fechas no son válidas.");
            if (numPersonas <= 0)
                throw new ArgumentException("El número de personas debe ser mayor a cero.");
            if (numHabitaciones <= 0)
                throw new ArgumentException("El número de habitaciones debe ser mayor a cero.");

            return await _repository.CalcularTarifaTotalAsync(sedeId, alojamientoId, numHabitaciones, numPersonas, fechaInicio, fechaFin, conLavanderia);
        }

        public async Task<int> CrearReservaAsync(Reserva reserva, List<DetalleReserva> detalles)
        {
            if (reserva == null)
                throw new ArgumentNullException("La reserva no puede ser nula.");
            if (detalles == null || detalles.Count == 0)
                throw new ArgumentException("Debe seleccionar al menos un alojamiento.");
            if (reserva.FechaLlegada >= reserva.FechaSalida)
                throw new ArgumentException("Las fechas de la reserva no son válidas.");

            reserva.EstadoReservaId = 1; // Pendiente
            reserva.FechaReserva = DateTime.Now;

            return await _repository.CrearReservaAsync(reserva, detalles);
        }

        public async Task<List<Reserva>> ObtenerReservasPorUsuarioAsync(int usuarioId)
        {
            if (usuarioId <= 0)
                throw new ArgumentException("El ID de usuario no es válido.");

            return await _repository.ObtenerReservasPorUsuarioAsync(usuarioId);
        }

        public async Task<Reserva> ObtenerReservaPorIdAsync(int reservaId)
        {
            if (reservaId <= 0)
                throw new ArgumentException("El ID de reserva no es válido.");

            return await _repository.ObtenerReservaPorIdAsync(reservaId);
        }
    }
}
