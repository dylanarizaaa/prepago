using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4.SeguridadTransversal.Entidades.Entidades
{
    public class ResponseDescuento
    {
        public DateTime FechaCambio { get; set; }
        public string? Acta { get; set; }
        public List<ResponseDetalleConcepto> Conceptos { get; set; } = [];
    }
    public class ResponseDetalleConcepto
    {
        public string CodigoConcepto { get; set; } = string.Empty;
        public decimal Porcentaje { get; set; }
    }
}
