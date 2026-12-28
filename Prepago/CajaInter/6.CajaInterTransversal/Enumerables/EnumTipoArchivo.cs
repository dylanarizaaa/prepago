using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace _6.CajaInterTransversal.Enumerables
{
    public enum EnumTipoArchivo
    {
        [Display(Name = "Distribucion pagos pendientes")]
        ReporteDistribucionPagosPendientes = 1,
        [Display(Name = "Pagos pendientes")]
        ReportePagosPendientes = 2,
        [Display(Name = "Distribucion pagos realizados")]
        ReporteDistribucionPagosRealizados = 3,
        [Display(Name = "Tiempo de Pago")]
        ReporteTiempoPago = 4,
        [Display(Name = "Dinero movido")]
        ReporteDineroMovido = 5,
        [Display(Name = "Caja Interpay")]
        ReporteCajaInterpay = 6
    }
}
