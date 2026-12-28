namespace _6.CajaInterTransversal.Entidades.Request
{
    public class RequestDetalladoVentasDescuento
    {
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string? Cedula { get; set; }
        public int Pagina { get; set; } = 1;
        public int CantidadRegistros { get; set; } = 10;
    }
}
