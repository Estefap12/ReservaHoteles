using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FODUN.Entities.DTOs
{
    public class TarifaDTO
    {
        public int TarifaId { get; set; }
        public string Sede { get; set; }
        public string Temporada { get; set; }
        public int NumHabitaciones { get; set; }
        public decimal ValorNoche { get; set; }
        public decimal ValorPersonaAdicional { get; set; }
        public decimal ValorCalculado { get; set; }
    }
}
