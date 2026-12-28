using _4.SeguridadTransversal.Entidades.Enumerables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace _4.SeguridadTransversal.Entidades.Diccionario
{
    public static class ApiRoutes
    {
        public static readonly Dictionary<EnumApiEndpoint, string> Routes = new()
        {
            { EnumApiEndpoint.PagarPrepago, "api/Transacciones/PagarPregago" },
            { EnumApiEndpoint.EnviarMensajeOTP, "api/Transacciones/Mensajeria/EnviarMensajeOTP" },
            { EnumApiEndpoint.EstadoLoteSolicitudRetiro, "api/Transacciones/EstadoLoteSolicitudRetiro" },
            { EnumApiEndpoint.MarcarRegistroCajaBancoAuxiliar, "api/Transacciones/MarcarRegistroCajaBancoAuxiliar" },
            { EnumApiEndpoint.ConsultarCuentaPrepago, "api/Saldos/ConsultarCuentaPrepago" },
            { EnumApiEndpoint.ConsultarPreciosSolcitudTransferencia, "api/Saldos/ConsultarPreciosSolcitudTransferencia" },
            { EnumApiEndpoint.AnulacionGuia, "api/Transacciones/AnulacionGuia" },
            { EnumApiEndpoint.ConsultarUltimoDescuentoCliente, "api/Descuento/ConsultarDescuentos" }
        };
    }
}
