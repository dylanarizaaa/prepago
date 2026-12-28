using _6.TransaccionesTransversal.Enumerables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Entidades
{
    public class ResponseGeneracionQR
    {
        public long IdGeneracionCodigoQR { get; set; }
        public string? QR { get; set; }
        public EnumEstadoCodigoQR Estado { get; set; }
        public short TiempoExpiracionCodigoQR { get; set; }
        public short TiempoIntervaloConsultaCodigoQR { get; set; }
    }
}
