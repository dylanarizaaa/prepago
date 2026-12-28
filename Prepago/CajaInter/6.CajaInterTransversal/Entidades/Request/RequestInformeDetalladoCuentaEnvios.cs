namespace _6.CajaInterTransversal.Entidades.Request
{
    public class RequestInformeDetalladoCuentaEnvios
    {
        public List<string>? Guias { get; set; }

        public DateTime? FechaInicio { get; set; }

        public DateTime? FechaFin { get; set; }

        public string? Cedula { get; set; }

        public int? Pagina { get; set; }

        public int? TamanoPagina { get; set; }
    }
}
