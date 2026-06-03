using System.Collections.Generic;

namespace FODUN.Entities
{
    public class Sede
    {
        public int SedeId { get; set; }
        public int TipoSedeId { get; set; }
        public string Nombre { get; set; }
        public string? Descripcion { get; set; }    // ← nullable
        public string? Ubicacion { get; set; }      // ← nullable
        public int CapacidadTotal { get; set; }
        public string? ImagenUrl { get; set; }      // ← nullable
        public bool Activo { get; set; }

        public TipoSede TipoSede { get; set; }
        public ICollection<Alojamiento> Alojamientos { get; set; }
    }
}