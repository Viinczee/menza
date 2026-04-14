using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menza.Models
{
    public class VendegNapiEtkezes
    {
            public int Id { get; set; }
            public int VendegId { get; set; }
            public Vendeg Vendeg { get; set; }

            public int NapiEtkezesId { get; set; }
            public NapiEtkezes kapcsoloNapiEtkezes { get; set; }
        }
    }

