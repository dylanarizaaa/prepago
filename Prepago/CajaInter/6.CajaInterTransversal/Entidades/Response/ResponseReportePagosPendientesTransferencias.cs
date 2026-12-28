using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.CajaInterTransversal.Entidades.Response
{
    public class ResponseReportePagosPendientesTransferencias
    {
        [Display(Name = "Id movimiento")]
        public long IdMovimiento { get; set; }
        [Display(Name = "PPG")]
        public string IdSolicitudCPX { get; set; }
        [Display(Name = "Cédula")]
        public string Cedula { get; set; }
        public string Entidad { get; set; }
        [Display(Name = "Tipo movimiento")]
        public string TipoMovimiento { get; set; }
        public decimal Valor { get; set; }
    }
}
