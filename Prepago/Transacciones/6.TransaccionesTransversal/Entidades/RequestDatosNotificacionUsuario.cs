namespace _6.TransaccionesTransversal.Entidades
{
    public class RequestDatosNotificacionUsuario
    {
        public string? Correo { get; set; }
        public string? Celular { get; set; }
        public string NombreUsuario { get; set; }
        public List<string> Parametros { get; set; } = [];
        public int IdAplicacion { get; set; }
        public int IdProceso{ get; set; }
        public int IdMensaje { get; set; }
        public string? CuerpoMensaje { get; set; }
    }
}
