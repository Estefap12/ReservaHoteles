namespace FODUN.Entities
{
    public class DetalleReserva
    {
        public int DetalleReservaId { get; set; }
        public int ReservaId { get; set; }
        public int AlojamientoId { get; set; }
        public DateTime FechaLlegada { get; set; }
        public DateTime FechaSalida { get; set; }
        public decimal ValorNoche { get; set; }
        public int NumNoches { get; set; }
        public decimal SubTotal { get; set; }

        public Reserva? Reserva { get; set; }
        public Alojamiento? Alojamiento { get; set; }
    }
}