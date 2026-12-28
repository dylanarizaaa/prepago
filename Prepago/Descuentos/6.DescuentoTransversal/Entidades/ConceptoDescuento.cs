using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.DescuentoTransversal.Entidades
{
    public class ConceptoDescuento
    {
        public int IdConcepto { get; set; }
        public string? NombreConcepto { get; set; } = string.Empty;
        public decimal PorcentajeDescuentoConcepto { get; set; }
    }
}
