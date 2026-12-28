using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.CajaInterTransversal.Entidades.Response
{
    public class ResponseReportePagosPendientes
    {
        [Display(Name = "Fecha desde")]
        public DateTime FechaInicio { get; set; }
        [Display(Name = "Fecha hasta")]
        public DateTime FechaFin { get; set; }
        public string Banco { get; set; }
        [Display(Name = "Valor por pagar")]
        public decimal ValorPendiente { get; set; }
        public decimal Porcentaje { get; set; }
    }
}
