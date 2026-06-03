using FODUN.Entities;
using FODUN.Entities.DTOs;

namespace FODUN.DAL.Repositories
{
    public interface IReservaRepository
    {
        Task<List<Sede>> ObtenerSedesAsync();
        Task<Sede> ObtenerSedePorIdAsync(int sedeId);
        Task<List<DisponibilidadDTO>> ObtenerDisponibilidadAsync(int sedeId, DateTime fechaInicio, DateTime fechaFin);
        Task<List<DisponibilidadDTO>> ObtenerDisponibilidadPorPersonasAsync(int sedeId, DateTime fechaInicio, DateTime fechaFin, int numPersonas);
        Task<List<TarifaDTO>> ConsultarTarifasAsync(int sedeId, DateTime fechaInicio, DateTime fechaFin, int numPersonas, int? alojamientoId);
        Task<CalculoTarifaDTO> CalcularTarifaTotalAsync(int sedeId, int? alojamientoId, int numHabitaciones, int numPersonas, DateTime fechaInicio, DateTime fechaFin, bool conLavanderia);
        Task<int> CrearReservaAsync(Reserva reserva, List<DetalleReserva> detalles);
        Task<List<Reserva>> ObtenerReservasPorUsuarioAsync(int usuarioId);
        Task<Reserva> ObtenerReservaPorIdAsync(int reservaId);
    }
}
