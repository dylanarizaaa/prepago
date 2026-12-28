using _6.TransaccionesTransversal.Enumerables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Entidades
{
    public class ResponseCancelarQR
    {
        public EnumEstadoCodigoQR Estado { get; set; }
        public string? Mensaje { get; set; }
        public string? NumeroAprobacionCodigoQR { get; set; }
        public string? FranquiciaAprobacionCodigoQR { get; set; }
    }
}
