using _6.TransaccionesTransversal.Enumerables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Entidades
{
    public class ResponseConsultaCodigoQR
    {
        public EnumEstadoCodigoQR EstadoCodigoQR { get; set; }
        public string? NumeroAprobacionCodigoQR { get; set; }
        public string? FranquiciaAprobacionCodigoQR { get; set; }
    }
}
