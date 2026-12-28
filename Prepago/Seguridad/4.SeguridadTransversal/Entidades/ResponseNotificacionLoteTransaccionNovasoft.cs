using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4.SeguridadTransversal.Entidades.Entidades
{
    public class ResponseNotificacionLoteTransaccionNovasoft
    {
        public string? NumeroOrdenCXP { get; set; }
        public bool RespuestaNotificacion { get; set; }
        public string? NumeroTransaccion { get; set; }
        public string? Mensaje { get; set; }
    }
}
