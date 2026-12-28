namespace _4.SeguridadTransversal.Entidades
{
    public class RespuestaGeneral<T>
    {
        public bool Error { get; set; }
        public string? Mensaje { get; set; }
        public T? Resultado { get; set; }
        public int StatusCode { get; set; }
        public string? Descripcion { get; set; }
    }
}
