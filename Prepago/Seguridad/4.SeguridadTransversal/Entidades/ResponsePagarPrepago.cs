using _4.SeguridadTransversal.Entidades.Enumerables;

namespace _4.SeguridadTransversal.Entidades
{
    public class ResponsePagarPrepago
    {
        public long IdMovimiento { get; set; }
        public bool PagoRealizado { get; set; }
        public DateTime FechaCreacionCodigo { get; set; }
        public int TiempoBloqueoEnvioCodTrans { get; set; }
        public EnumEstadosValidacionCodigoTransaccional EstadosValidacionEnvioCodigoTransaccional { get; set; }
    }
}
