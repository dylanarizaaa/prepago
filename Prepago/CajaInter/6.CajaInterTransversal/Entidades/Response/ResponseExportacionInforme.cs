namespace _6.CajaInterTransversal.Entidades.Response
{
    public class ResponseObtenerInformeDescuento
    {
        public string UrlDescarga { get; set; } = string.Empty;
        public string NombreArchivo { get; set; } = string.Empty;
        public DateTime FechaExpiracionUtc { get; set; }
        public string CorreoDestinatario { get; set; } = string.Empty;
        public bool CorreoEnviado { get; set; }
    }
}
