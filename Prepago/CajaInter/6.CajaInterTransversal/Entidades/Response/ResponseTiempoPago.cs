using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.CajaInterTransversal.Entidades.Response
{
    public class ResponseTiempoPago
    {
        public DateTime FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public long? IdMovimiento { get; set; }
        public int TiempoEnPagar { get; set; }
    }
}
