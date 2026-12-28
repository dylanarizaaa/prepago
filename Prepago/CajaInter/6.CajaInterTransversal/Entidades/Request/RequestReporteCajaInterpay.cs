using _6.CajaInterTransversal.Enumerables;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.CajaInterTransversal.Entidades.Request
{
    public class RequestReporteCajaInterpay
    {
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public EnumTipoMovimiento TipoMovimiento { get; set; }
        public EnumNaturalezaMovimiento Naturaleza { get; set; }
        public int NumeroPagina { get; set; }
        public int TamanoPagina { get; set; }

        [StringLength(20)]
        public string? TipoDocumento { get; set; }

        [StringLength(50)]
        public string? NumeroDocumento { get; set; } 
    }
}
