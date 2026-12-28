namespace _6.CajaInterTransversal.Entidades.Request
{
    public class RequestApiEnviarMensaje
    {
        public List<string> Destinatarios { get; set; } = new();
        public List<ParametroMensaje> ParametrosMensaje { get; set; } = new();
        public List<string> ParametrosAsunto { get; set; } = new();
        public RequestSolicitudNotificacion SolicitudNotificacionRequest { get; set; } = new();
        public bool? RegistroValido { get; set; } = false;
        public bool Reintento { get; set; } = false;
    }
}
