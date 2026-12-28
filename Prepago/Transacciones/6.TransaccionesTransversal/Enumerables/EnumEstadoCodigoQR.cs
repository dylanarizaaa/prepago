using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Enumerables
{
    public enum EnumEstadoCodigoQR : short
    {
        Rechazado = 0,
        Aprobado = 1,
        EnProceso = 2,
        Cancelado = 3,
        Expirado = 4
    }
}
