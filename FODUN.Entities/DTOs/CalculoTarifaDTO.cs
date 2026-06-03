using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FODUN.Entities.DTOs
{
    public class CalculoTarifaDTO
    {
        public int SedeId { get; set; }
        public int NumHabitaciones { get; set; }
        public int NumPersonas { get; set; }
        public int PersonasAdicionales { get; set; }
        public DateTime FechaLlegada { get; set; }
        public DateTime FechaSalida { get; set; }
        public int TotalNoches { get; set; }
        public int DiasOrdinarios { get; set; }
        public int DiasEspeciales { get; set; }
        public decimal ValorNocheOrdinaria { get; set; }
        public decimal ValorNocheEspecial { get; set; }
        public decimal SubtotalOrdinario { get; set; }
        public decimal SubtotalEspecial { get; set; }
        public decimal ValorLavanderia { get; set; }
        public decimal ValorTotal { get; set; }
    }
}
