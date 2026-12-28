using System.ComponentModel.DataAnnotations;

namespace _6.CajaInterTransversal.Enumerables;

public enum EnumTipoReporteInformeExcel
{
    [Display(Name = "Informe detallado de ventas con descuento InterPay")]
    InformeDetalladoVentasDescuento = 1,

    [Display(Name = "Informe descuento por cliente")]
    InformeDescuentoCliente = 2
}
