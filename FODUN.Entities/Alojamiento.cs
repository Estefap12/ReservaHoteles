namespace FODUN.Entities
{
    public class Alojamiento
    {
        public int AlojamientoId { get; set; }
        public int SedeId { get; set; }
        public string Numero { get; set; }
        public string? Descripcion { get; set; }    // ← nullable
        public int Capacidad { get; set; }
        public bool TieneCocineta { get; set; }
        public bool TieneBano { get; set; }
        public bool TieneTelevision { get; set; }
        public bool TieneNevera { get; set; }
        public bool TieneTerrazaa { get; set; }
        public bool EsNuevo { get; set; }
        public bool Activo { get; set; }

        public Sede Sede { get; set; }
    }
}