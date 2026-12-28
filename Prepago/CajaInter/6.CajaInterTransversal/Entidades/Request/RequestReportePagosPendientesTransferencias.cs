using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.CajaInterTransversal.Entidades.Request
{
    public class RequestReportePagosPendientesTransferencias
    {
        public DateTime FechaInicial { get; set; }
        public DateTime FechaFinal { get; set; }

        [StringLength(100)]
        public string? Entidad { get; set; }
        public int NumeroPagina { get; set; }
        public int TamanioPagina { get; set; }
    }
}
