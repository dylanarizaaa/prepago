using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.CajaInterTransversal.Entidades.Response
{
    public class ResponseReportePagosRealizados
    {
        [Display(Name = "Fecha de pago")]
        public DateTime? FechaPago { get; set; }
        [Display(Name = "Id movimiento")]
        public long? IdMovimiento { get; set; }
        [Display(Name = "Banco")]
        public string Banco { get; set; }
        [Display(Name = "Valor pagado")]
        public decimal ValorPagado { get; set; }
    }
}
