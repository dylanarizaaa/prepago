using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Enumerables
{
    public enum EnumTipoPeticionMediosDePago
    {
        ConsultaEstadoRecarga = 1,
        RecargaNequi = 2,
        ProcesarNotificacionEstado = 3,
        ObtenerIdTransaccionNequi = 4,
        RecargaPayzen = 5,
        ConsultaWsPayzen = 6,
    }
}
