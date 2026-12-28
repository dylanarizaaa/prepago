using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4.SeguridadTransversal.Entidades.Enumerables
{
    /// <summary>
    /// Estados de validacion del codigo transaccional
    /// </summary>
    public enum EnumEstadosValidacionCodigoTransaccional
    {
        ErrorValidandoCodigo = 0,
        CodigoCorrecto = 1,
        CodigoIncorrecto = 2,
        TiempoExpiradoDelCodigo = 3,
        MaximoIntentosFallidosPermitidos = 4
    }
}
