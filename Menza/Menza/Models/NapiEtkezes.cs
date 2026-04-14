using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menza.Models
{
    public class NapiEtkezes
    {
        public int ID { get; set; }
        public DateOnly Datum { get; set; }
        public Leves Leves { get; set; }
        public int LevesId { get; set; }
        public Foetel Foetel { get; set; }
        public int FoetelId { get; set; }
        public Desszert? Desszert { get; set; } 
        public int? DesszertId { get; set; }
    }
}
