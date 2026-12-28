using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.DescuentoTransversal.Entidades
{
    public class RequestSolicitudNotificacion
    {
        public long IdSolicitudNotificacion { get; set; } = 0;
        public int? IdMedioEnvio { get; set; }
        public int IdFormaEnvio { get; set; } = 1;
        public int? IdAplicacion { get; set; }
        public int? IdProceso { get; set; }
        public int IdMensajeSolicitud { get; set; }
        public string IpSolicitud { get; set; } = string.Empty;
        public DateTime FechaHoraCreacion { get; set; }
        public string UsuarioCreacion { get; set; } = string.Empty;
        public string CorreoDestinatario { get; set; } = string.Empty;
        public string TelefonoDestinatario { get; set; } = string.Empty;
        public string IdentificacionCliente { get; set; } = string.Empty;
        public int? IdProveedor { get; set; } = 0;
        public int? IdEstadoSolicitudNotificacion { get; set; } = 0;
    }
}
