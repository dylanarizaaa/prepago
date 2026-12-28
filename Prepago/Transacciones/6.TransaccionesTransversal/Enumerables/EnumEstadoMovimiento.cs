using System.ComponentModel;

namespace _6.TransaccionesTransversal.Enumerables
{
    public enum EnumEstadoMovimiento : short
    {
        [Description("Movimiento proceso")]
        EnProceso = 1,
        [Description("Movimiento aprobado")]
        Aprobado = 2,
        [Description("Movimiento rechazado")]
        Rechazado = 3
    }
}
