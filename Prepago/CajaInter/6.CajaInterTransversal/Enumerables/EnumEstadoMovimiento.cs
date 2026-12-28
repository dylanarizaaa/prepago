using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.CajaInterTransversal.Enumerables
{
    public enum EnumEstadoMovimiento : short
    {
        [Description("Movimiento proceso")]
        EnProceso = 1,
        [Description("Movimiento aprobado")]
        Aprobado = 2,
        [Description("Movimieento rechazado")]
        Rechazado = 3
    }
}
