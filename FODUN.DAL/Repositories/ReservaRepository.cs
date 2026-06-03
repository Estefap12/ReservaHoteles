using FODUN.DAL.Context;
using FODUN.Entities;
using FODUN.Entities.DTOs;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FODUN.DAL.Repositories
{
    public class ReservaRepository : IReservaRepository
    {
        private readonly FodunDbContext _context;

        public ReservaRepository(FodunDbContext context)
        {
            _context = context;
        }

        public async Task<List<Sede>> ObtenerSedesAsync()
        {
            return await _context.Sedes
                .Include(s => s.TipoSede)
                .Where(s => s.Activo)
                .ToListAsync();
        }

        public async Task<Sede> ObtenerSedePorIdAsync(int sedeId)
        {
            return await _context.Sedes
                .Include(s => s.TipoSede)
                .Include(s => s.Alojamientos)
                .FirstOrDefaultAsync(s => s.SedeId == sedeId);
        }

        public async Task<List<DisponibilidadDTO>> ObtenerDisponibilidadAsync(
            int sedeId, DateTime fechaInicio, DateTime fechaFin)
        {
            var result = await _context.Database
                .SqlQueryRaw<DisponibilidadDTO>(
                    "EXEC sp_DisponibilidadPorFechas @SedeId, @FechaInicio, @FechaFin",
                    new SqlParameter("@SedeId", sedeId),
                    new SqlParameter("@FechaInicio", fechaInicio.Date),
                    new SqlParameter("@FechaFin", fechaFin.Date))
                .ToListAsync();
            return result;
        }

        public async Task<List<DisponibilidadDTO>> ObtenerDisponibilidadPorPersonasAsync(
            int sedeId, DateTime fechaInicio, DateTime fechaFin, int numPersonas)
        {
            var result = await _context.Database
                .SqlQueryRaw<DisponibilidadDTO>(
                    "EXEC sp_DisponibilidadPorFechasYPersonas @SedeId, @FechaInicio, @FechaFin, @NumPersonas",
                    new SqlParameter("@SedeId", sedeId),
                    new SqlParameter("@FechaInicio", fechaInicio.Date),
                    new SqlParameter("@FechaFin", fechaFin.Date),
                    new SqlParameter("@NumPersonas", numPersonas))
                .ToListAsync();
            return result;
        }

        public async Task<List<TarifaDTO>> ConsultarTarifasAsync(
            int sedeId, DateTime fechaInicio, DateTime fechaFin, int numPersonas, int? alojamientoId)
        {
            var result = await _context.Database
                .SqlQueryRaw<TarifaDTO>(
                    "EXEC sp_ConsultarTarifas @SedeId, @FechaInicio, @FechaFin, @NumPersonas, @AlojamientoId",
                    new SqlParameter("@SedeId", sedeId),
                    new SqlParameter("@FechaInicio", fechaInicio.Date),
                    new SqlParameter("@FechaFin", fechaFin.Date),
                    new SqlParameter("@NumPersonas", numPersonas),
                    new SqlParameter("@AlojamientoId", (object)alojamientoId ?? DBNull.Value))
                .ToListAsync();
            return result;
        }

        public async Task<CalculoTarifaDTO> CalcularTarifaTotalAsync(
       int sedeId, int? alojamientoId, int numHabitaciones, int numPersonas,
       DateTime fechaInicio, DateTime fechaFin, bool conLavanderia)
        {
            var conn = _context.Database.GetDbConnection();
            try
            {
                await conn.OpenAsync();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "sp_CalcularTarifaTotal";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@SedeId", sedeId));
                cmd.Parameters.Add(new SqlParameter("@AlojamientoId", (object)alojamientoId ?? DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@NumHabitaciones", numHabitaciones));
                cmd.Parameters.Add(new SqlParameter("@NumPersonas", numPersonas));
                cmd.Parameters.Add(new SqlParameter("@FechaInicio", fechaInicio.Date));
                cmd.Parameters.Add(new SqlParameter("@FechaFin", fechaFin.Date));
                cmd.Parameters.Add(new SqlParameter("@ConLavanderia", conLavanderia));

                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new CalculoTarifaDTO
                    {
                        SedeId = reader.GetInt32(reader.GetOrdinal("SedeId")),
                        NumHabitaciones = reader.GetInt32(reader.GetOrdinal("NumHabitaciones")),
                        NumPersonas = reader.GetInt32(reader.GetOrdinal("NumPersonas")),
                        PersonasAdicionales = reader.GetInt32(reader.GetOrdinal("PersonasAdicionales")),
                        FechaLlegada = reader.GetDateTime(reader.GetOrdinal("FechaLlegada")),
                        FechaSalida = reader.GetDateTime(reader.GetOrdinal("FechaSalida")),
                        TotalNoches = reader.GetInt32(reader.GetOrdinal("TotalNoches")),
                        DiasOrdinarios = reader.GetInt32(reader.GetOrdinal("DiasOrdinarios")),
                        DiasEspeciales = reader.GetInt32(reader.GetOrdinal("DiasEspeciales")),
                        ValorNocheOrdinaria = reader.GetDecimal(reader.GetOrdinal("ValorNocheOrdinaria")),
                        ValorNocheEspecial = reader.GetDecimal(reader.GetOrdinal("ValorNocheEspecial")),
                        SubtotalOrdinario = reader.GetDecimal(reader.GetOrdinal("SubtotalOrdinario")),
                        SubtotalEspecial = reader.GetDecimal(reader.GetOrdinal("SubtotalEspecial")),
                        ValorLavanderia = reader.GetDecimal(reader.GetOrdinal("ValorLavanderia")),
                        ValorTotal = reader.GetDecimal(reader.GetOrdinal("ValorTotal"))
                    };
                }
                return null;
            }
            finally
            {
                if (conn.State == System.Data.ConnectionState.Open)
                    await conn.CloseAsync();
            }
        }
        public async Task<int> CrearReservaAsync(Reserva reserva, List<DetalleReserva> detalles)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                reserva.FechaReserva = DateTime.Now;
                _context.Reservas.Add(reserva);
                await _context.SaveChangesAsync();

                foreach (var detalle in detalles)
                {
                    detalle.ReservaId = reserva.ReservaId;
                    _context.DetalleReservas.Add(detalle);
                }
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return reserva.ReservaId;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<Reserva>> ObtenerReservasPorUsuarioAsync(int usuarioId)
        {
            return await _context.Reservas
                .Include(r => r.Sede)
                .Include(r => r.EstadoReserva)
                .Include(r => r.Detalles)
                .Where(r => r.UsuarioId == usuarioId)
                .OrderByDescending(r => r.FechaReserva)
                .ToListAsync();
        }

        public async Task<Reserva> ObtenerReservaPorIdAsync(int reservaId)
        {
            return await _context.Reservas
                .Include(r => r.Sede)
                .Include(r => r.EstadoReserva)
                .Include(r => r.Detalles)
                    .ThenInclude(d => d.Alojamiento)
                .FirstOrDefaultAsync(r => r.ReservaId == reservaId);
        }
    }
}