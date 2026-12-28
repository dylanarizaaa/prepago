using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.CajaInterTransversal.Entidades.Request
{
    public class RequestReporteMovimientosCliente
    {
        [StringLength(50)]
        public string? Cedula {  get; set; }
        public int? Anio { get; set; }
        public int NumeroPagina { get; set; }
        public int TamanoPagina { get; set; }
    }
}
