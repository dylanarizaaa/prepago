using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Enumerables
{
    /// <summary>
    /// Estados de validacion del codigo transaccional
    /// </summary>
    public enum EnumEstadosValidacionCodigoTransaccional
    {
        ErrorValidandoMovimiento = 0,
        CodigoCorrecto = 1,
        CodigoIncorrecto = 2,
        TiempoExpiradoDelCodigo = 3,
        MaximoIntentosFallidosPermitidos = 4,
        CodigoYaValidado = 5
    }
}
