namespace FODUN.Entities
{
    public class Reserva
    {
        public int ReservaId { get; set; }
        public int UsuarioId { get; set; }
        public int SedeId { get; set; }
        public int EstadoReservaId { get; set; }
        public DateTime FechaReserva { get; set; }
        public DateTime FechaLlegada { get; set; }
        public DateTime FechaSalida { get; set; }
        public int NumPersonas { get; set; }
        public int NumHabitaciones { get; set; }
        public bool SolicitudLavanderia { get; set; }
        public int DiasOrdinarios { get; set; }
        public int DiasEspeciales { get; set; }
        public decimal ValorHabitaciones { get; set; }
        public decimal ValorLavanderia { get; set; }
        public decimal ValorTotal { get; set; }
        public string? Observaciones { get; set; } 
        public Usuario Usuario { get; set; }
        public Sede Sede { get; set; }
        public EstadoReserva EstadoReserva { get; set; }
        public ICollection<DetalleReserva> Detalles { get; set; }
    }
}