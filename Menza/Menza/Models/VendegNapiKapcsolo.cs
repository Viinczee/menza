using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menza.Models
{
    public class VendegNapiKapcsolo
    {
        public Vendeg kapcsoloVendeg { get; set; }
        public int VendegId { get; set; }
        public NapiEtkezes kapcsoloNapi { get; set; }
        public int NapiEtkezesId { get; set; }

    }
}
