using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Entidades.Payzen
{
    //aqs Respuesta genérica del servicio de Medios de Pago (PayZen)
    public class ResponsePayzenWs<T>
    {
        public int CodigoEstado { get; set; }
        public bool RespuestaEstado { get; set; }
        public string? Mensaje { get; set; }
        public List<string>? Errores { get; set; }
        public string? MensajeError { get; set; }
        public T? Valores { get; set; }
    }
}
