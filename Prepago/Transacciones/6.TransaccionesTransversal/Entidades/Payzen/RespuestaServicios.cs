using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Entidades.Payzen
{
    //aqs DTO que representa el objeto Valores que devuelve la API de pagos para el token
    public class RespuestaServicios
    {
        public long IdSolicitud { get; set; }
        public string? IdSolicitudPayZen { get; set; }
        public long IdEstado { get; set; }
        public string? Estado { get; set; }
        public string? FormToken { get; set; }
    }
}
