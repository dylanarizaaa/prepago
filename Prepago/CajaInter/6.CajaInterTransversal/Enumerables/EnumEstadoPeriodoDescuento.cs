using System.ComponentModel;

namespace _6.CajaInterTransversal.Enumerables
{
    public enum EnumEstadoPeriodoDescuento
    {
        [Description("Pendiente")]
        Pendiente = 1,
        [Description("Aprobado")]
        Aprobado = 2,
        [Description("Rechazado")]
        Rechazado = 3,
        [Description("Cancelado")]
        Cancelado = 4
    }
}
