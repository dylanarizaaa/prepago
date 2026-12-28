using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.DescuentoTransversal.Entidades
{
    public class RangoDetalle
    {
        public int IdRango { get; set; }
        public int RangoDesde { get; set; }
        public int RangoHasta { get; set; }
        public decimal RangoDesdePromedio { get; set; }
        public decimal RangoHastaPromedio { get; set; }
        public List<RangoConceptoDetalle> Conceptos { get; set; } = [];
    }

    public class RangoConceptoDetalle
    {
        public int IdConcepto { get; set; }
        public decimal PorcentajeDescuento { get; set; }
        public string NombreConcepto { get; set; } = string.Empty;
        public string CodigoConcepto { get; set; } = string.Empty;
    }
}
