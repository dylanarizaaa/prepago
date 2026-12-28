namespace _6.CajaInterTransversal.Entidades.Request
{
    public class RequestDatosNotificacionUsuario
    {
        public string Correo { get; set; }
        public string NombreUsuario { get; set; }
        public List<string> Parametros { get; set; } = [];
        public int IdAplicacion { get; set; }
        public int IdProcesoCorreo { get; set; }
        public int IdMensajeCorreo { get; set; }
        public string? CuerpoMensaje { get; set; }
    }
}
