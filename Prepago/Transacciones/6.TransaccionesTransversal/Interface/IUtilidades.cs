namespace _6.TransaccionesTransversal.Interface
{
    public interface IUtilidades
    {
        public DateTime ObtenerFechaColombia();
        public int ObtenerIdAplicacion();
        public string ObtenerUsuario();
        public Task EnvioSmsAWSAsync(string? mensaje, string? celular);
        public Task EnvioEmailAWSAsync(string? mensajeHtml, string? asunto, string? correoDestinatario);
        public string DesencriptarCuentaBancaria(string transitmessage);
    }
}
