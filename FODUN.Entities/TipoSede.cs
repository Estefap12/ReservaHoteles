using System.Collections.Generic;

namespace FODUN.Entities
{
    public class TipoSede
    {
        public int TipoSedeId { get; set; }
        public string Nombre { get; set; }
        public string? Descripcion { get; set; }    // ← nullable

        public ICollection<Sede> Sedes { get; set; }
    }
}