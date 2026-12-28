using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.CajaInterTransversal.Entidades.Response
{
    public class ResponseReporteMovimientoCajaInterpay
    {          
        public DateTime FechaMovimiento { get; set; }
        public string TipoMovimiento { get; set; }
        public string NombreCliente { get; set; }
        public string TipoIdentificacionCliente { get; set; }
        public string IdentificacionCliente { get; set; }
        public string Usuario { get; set; }
        public decimal Valor { get; set; }
        public string Naturaleza { get; set; }
        public List<ResponseDetallePago>? DetallePago { get; set; }
        public string? IdAprobacion { get; set; }
        public string? IdTransaccion { get; set; }
        public string? Estado { get; set; } 
    }
}
