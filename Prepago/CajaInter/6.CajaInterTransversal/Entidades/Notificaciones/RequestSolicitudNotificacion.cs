namespace _6.CajaInterTransversal.Entidades.Notificaciones
{
    public class RequestSolicitudNotificacion
    {
        public int IdFormaEnvio { get; set; } = 2;
        public int? IdMedioEnvio { get; set; }
        public int? IdAplicacion { get; set; }
        public int? IdProceso { get; set; }
        public int IdMensajeSolicitud { get; set; }
        public string IpSolicitud { get; set; } = string.Empty;
        public DateTime FechaHoraCreacion { get; set; }
        public string UsuarioCreacion { get; set; } = string.Empty;
        public string CorreoDestinatario { get; set; } = string.Empty;
        public string TelefonoDestinatario { get; set; } = string.Empty;
        public string IdentificacionCliente { get; set; } = "Prepago CajaInter";
    }
}
