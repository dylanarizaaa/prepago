namespace _6.CajaInterTransversal.Entidades.Notificaciones
{
    public class RequestApiEnviarMensaje
    {
        public List<string> Destinatarios { get; set; } = [];
        public List<ParametroMensaje> ParametrosMensaje { get; set; } = [];
        public List<string> ParametrosAsunto { get; set; } = [];
        public RequestSolicitudNotificacion SolicitudNotificacionRequest { get; set; } = new();
        public bool Reintento { get; set; }
    }
}
