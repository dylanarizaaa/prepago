using _6.TransaccionesTransversal.Enumerables;

namespace _6.TransaccionesTransversal.Entidades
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
