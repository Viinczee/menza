using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menza.Models
{
    public class Vendeg
    {
        public int Id { get; set; }   
        public string VendegNev { get; set; }
        public bool Diak { get; set; } = true;

    }
}
