using _6.TransaccionesTransversal.Enumerables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Entidades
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
