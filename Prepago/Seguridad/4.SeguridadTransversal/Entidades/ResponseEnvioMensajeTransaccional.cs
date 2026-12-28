using _4.SeguridadTransversal.Entidades.Enumerables;

namespace _4.SeguridadTransversal.Entidades
{
    public class ResponseEnvioMensajeTransaccional
    {
        public int TiempoExpiracionCodigoTransaccional { get; set; }
        public int TiempoBloqueoEnvioMensajes { get; set; }
        public int MaxMensajesEnviadosCodTrans { get; set; }
        public DateTime FechaCreacionCodigo { get; set; }
        public EnumEstadosEnvioCodigoTransaccional EstadosValidacionEnvioCodigoTransaccional { get; set; }
    }
}
