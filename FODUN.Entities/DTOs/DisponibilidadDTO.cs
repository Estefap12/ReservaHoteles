namespace FODUN.Entities.DTOs
{
    public class DisponibilidadDTO
    {
        public int AlojamientoId { get; set; }
        public string Alojamiento { get; set; }
        public string? Descripcion { get; set; }
        public int Capacidad { get; set; }
        public string Sede { get; set; }
        public string? Ubicacion { get; set; }
        public int Disponible { get; set; }  
    }
}